using Backend.Models;

namespace Backend.Services;

public sealed class AppInfoService(IHostEnvironment environment) : IAppInfoService
{
    public AppInfo GetInfo() => new(
        "Казань-1 · Заявки на ремонт насосного оборудования",
        environment.EnvironmentName,
        "ЛР11");
}
