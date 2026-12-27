using Backend.Auth;
using Backend.Data;
using Backend.Dtos;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public sealed class RequestRuleException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}

public sealed class RepairRequestService(AppDbContext db, CurrentUser actor)
{
    private IQueryable<RepairRequest> VisibleRequests() => actor.IsEngineer
        ? db.RepairRequests.Where(r => r.AssigneeUserId == actor.Id)
        : db.RepairRequests;

    private static IQueryable<RepairRequestResponse> Responses(IQueryable<RepairRequest> query) =>
        query.AsNoTracking().Select(r => new RepairRequestResponse(
            r.Id, r.Number, r.Title, r.SiteId, r.Site.Name, r.Description,
            r.CreatedByUserId, r.CreatedAt, r.Status, r.AssigneeUserId,
            r.Assignee == null ? null : r.Assignee.Name,
            r.StartedAt, r.FinishedAt, r.CancellationReason));

    public Task<RepairRequestResponse[]> List() =>
        Responses(VisibleRequests().OrderByDescending(r => r.Id)).ToArrayAsync();

    public async Task<RepairRequestResponse> Get(int id) =>
        await Responses(VisibleRequests().Where(r => r.Id == id)).SingleOrDefaultAsync()
        ?? throw new RequestRuleException(404, "Заявка не найдена.");

    private async Task<RepairRequest> Find(int id) =>
        await db.RepairRequests.Where(r => r.Id == id).SingleOrDefaultAsync()
        ?? throw new RequestRuleException(404, "Заявка не найдена.");

    private async Task<RepairRequestResponse> Save(RepairRequest item)
    {
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new RequestRuleException(409, "Заявка уже изменена. Обновите карточку.");
        }
        return await Get(item.Id);
    }

    public async Task<RepairRequestResponse> Create(CreateRepairRequest body)
    {
        var title = body.Title.Trim();
        var description = body.Description.Trim();
        if (title.Length is < 5 or > 80)
            throw new RequestRuleException(400, "Тема должна содержать от 5 до 80 символов.");
        if (description.Length is < 10 or > 500)
            throw new RequestRuleException(400, "Описание должно содержать от 10 до 500 символов.");
        if (!await db.Sites.AnyAsync(s => s.Id == body.SiteId))
            throw new RequestRuleException(400, "Выберите существующий участок.");

        var item = new RepairRequest
        {
            Title = title,
            SiteId = body.SiteId,
            Description = description,
            CreatedByUserId = actor.Id
        };
        db.RepairRequests.Add(item);
        return await Save(item);
    }

    public async Task<RepairRequestResponse> Assign(int id, int userId)
    {
        var current = await Find(id);
        if (userId <= 0)
            throw new RequestRuleException(400, "Укажите идентификатор инженера.");
        var role = await db.Users.Where(u => u.Id == userId).Select(u => u.Role).SingleOrDefaultAsync();
        if (role == null)
            throw new RequestRuleException(404, "Инженер не найден.");
        if (role != "Engineer")
            throw new RequestRuleException(400, "Назначить можно только инженера.");
        if (current.Status is "Closed" or "Cancelled")
            throw new RequestRuleException(409, "Заявка уже завершена.");
        current.AssigneeUserId = userId;
        return await Save(current);
    }

    public async Task<RepairRequestResponse> Change(int id, ChangeStatus body)
    {
        var current = await Find(id);
        if (current.AssigneeUserId != null && current.AssigneeUserId != actor.Id)
            throw new RequestRuleException(403, "Заявка назначена другому инженеру.");
        if (body.Status is not ("New" or "InProgress" or "Closed" or "Cancelled"))
            throw new RequestRuleException(400, "Неизвестный статус.");
        if (body.Status == "Cancelled" ? string.IsNullOrWhiteSpace(body.CancellationReason)
                                       : body.CancellationReason != null)
            throw new RequestRuleException(400, "Причина обязательна только при отмене.");
        if (current.AssigneeUserId is null)
            throw new RequestRuleException(409, "Сначала назначьте инженера.");

        switch (current.Status, body.Status)
        {
            case ("New", "InProgress"):
                current.StartedAt = DateTimeOffset.UtcNow;
                break;
            case ("InProgress", "Closed" or "Cancelled"):
                current.FinishedAt = DateTimeOffset.UtcNow;
                current.CancellationReason = body.CancellationReason?.Trim();
                break;
            default:
                throw new RequestRuleException(409, "Переход между статусами запрещён.");
        }
        current.Status = body.Status;
        return await Save(current);
    }
}
