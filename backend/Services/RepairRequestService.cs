using Backend.Dtos;
using Backend.Models;

namespace Backend.Services;

public sealed class RequestRuleException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}

public sealed class RepairRequestService
{
    private readonly Dictionary<int, RepairRequest> requests = new();
    private readonly object gate = new();
    private int nextId = 1;

    private static readonly Dictionary<int, string> Sites = new()
    {
        [2] = "Водозабор", [4] = "Охлаждение", [7] = "Машинный зал"
    };
    private static readonly Dictionary<int, string> Engineers = new()
    {
        [5] = "Иван Орлов", [17] = "Анна Белова", [18] = "Марат Сафин"
    };

    private static RepairRequestResponse ToResponse(RepairRequest r) => new(
        r.Id, r.Number, r.Title, r.SiteId, Sites[r.SiteId], r.Description,
        r.CreatedByUserId, r.CreatedAt, r.Status, r.AssigneeUserId,
        r.AssigneeUserId is int userId ? Engineers[userId] : null,
        r.StartedAt, r.FinishedAt, r.CancellationReason);

    private RepairRequest Find(int id) => requests.TryGetValue(id, out var item)
        ? item : throw new RequestRuleException(404, "Заявка не найдена.");

    public RepairRequestResponse[] List()
    {
        lock (gate)
            return requests.Values.OrderByDescending(r => r.Id).Select(ToResponse).ToArray();
    }

    public RepairRequestResponse Get(int id)
    {
        lock (gate) return ToResponse(Find(id));
    }

    public RepairRequestResponse Create(CreateRepairRequest body)
    {
        var title = body.Title.Trim();
        var description = body.Description.Trim();
        if (title.Length is < 5 or > 80)
            throw new RequestRuleException(400, "Тема должна содержать от 5 до 80 символов.");
        if (description.Length is < 10 or > 500)
            throw new RequestRuleException(400, "Описание должно содержать от 10 до 500 символов.");
        if (!Sites.ContainsKey(body.SiteId))
            throw new RequestRuleException(400, "Выберите существующий участок.");

        lock (gate)
        {
            var id = nextId++;
            var item = new RepairRequest(id, $"НР-{id:0000}", title, body.SiteId,
                description, 3, DateTimeOffset.UtcNow);
            requests.Add(id, item);
            return ToResponse(item);
        }
    }

    public RepairRequestResponse Assign(int id, int userId)
    {
        lock (gate)
        {
            var current = Find(id);
            if (userId <= 0 || userId == 3)
                throw new RequestRuleException(400, "Укажите идентификатор инженера.");
            if (!Engineers.ContainsKey(userId))
                throw new RequestRuleException(404, "Инженер не найден.");
            if (current.Status is "Closed" or "Cancelled")
                throw new RequestRuleException(409, "Заявка уже завершена.");
            requests[id] = current with { AssigneeUserId = userId };
            return ToResponse(requests[id]);
        }
    }

    public RepairRequestResponse Change(int id, ChangeStatus body)
    {
        lock (gate)
        {
            var current = Find(id);
            if (body.Status is not ("New" or "InProgress" or "Closed" or "Cancelled"))
                throw new RequestRuleException(400, "Неизвестный статус.");
            if (body.Status == "Cancelled" ? string.IsNullOrWhiteSpace(body.CancellationReason)
                                           : body.CancellationReason != null)
                throw new RequestRuleException(400, "Причина обязательна только при отмене.");
            if (body.Status == "InProgress" && current.AssigneeUserId is null)
                throw new RequestRuleException(409, "Сначала назначьте инженера.");

            var now = DateTimeOffset.UtcNow;
            requests[id] = (current.Status, body.Status) switch
            {
                ("New", "InProgress") => current with { Status = body.Status, StartedAt = now },
                ("InProgress", "Closed" or "Cancelled") => current with
                {
                    Status = body.Status, FinishedAt = now,
                    CancellationReason = body.CancellationReason?.Trim()
                },
                _ => throw new RequestRuleException(409, "Переход между статусами запрещён.")
            };
            return ToResponse(requests[id]);
        }
    }
}
