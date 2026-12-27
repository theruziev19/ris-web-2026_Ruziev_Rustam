using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Auth;

public static class TrainingAccounts
{
    // Только для локального Development. Не меняем пароли уже созданных аккаунтов.
    public static async Task InitializeAsync(IServiceProvider services, string password)
    {
        // LoginRequest и однострочное поле входа должны принять исходное значение.
        if (password.Length is < 12 or > 256 || string.IsNullOrWhiteSpace(password)
            || password.Contains('\r') || password.Contains('\n'))
            throw new InvalidOperationException(
                "Учебный пароль должен содержать от 12 до 256 символов без переносов строк и не состоять из пробелов.");

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        var names = new Dictionary<int, string>
        {
            [3] = "dispatcher", [5] = "engineer", [17] = "engineer17",
            [18] = "engineer18", [19] = "chief"
        };
        var users = await db.Users.Where(u => u.Login == null && u.PasswordHash == null).ToListAsync();
        foreach (var user in users)
        {
            if (!names.TryGetValue(user.Id, out var login)) continue;
            user.Login = login;
            user.PasswordHash = hasher.HashPassword(user, password);
        }
        await db.SaveChangesAsync();
    }
}
