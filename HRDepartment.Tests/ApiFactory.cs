using HRDepartment.Api.Data;
using HRDepartment.Api.Models;
using HRDepartment.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace HRDepartment.Tests;

public class ApiFactory : WebApplicationFactory<Program>
{
    public const string AdminLogin = "admin";
    public const string AdminPassword = "Admin123!";
    public const string HrLogin = "kadrovik";
    public const string HrPassword = "Kadr123!";
    public const string ManagerLogin = "rukovoditel";
    public const string ManagerPassword = "Boss123!";

    private readonly string _dbName = Guid.NewGuid().ToString();
    private readonly InMemoryDatabaseRoot _root = new();

    public ApiFactory()
    {
        Environment.SetEnvironmentVariable("Jwt__Key", "test-key-test-key-test-key-test-key-0123456789");
        Environment.SetEnvironmentVariable("Jwt__Issuer", "HRDepartment.Api");
        Environment.SetEnvironmentVariable("Jwt__Audience", "HRDepartment.Client");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>(o => o
                .UseInMemoryDatabase(_dbName, _root)
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        Seed(scope.ServiceProvider.GetRequiredService<AppDbContext>());
        return host;
    }

    private static void Seed(AppDbContext db)
    {
        db.Roles.AddRange(
            new Role { RoleId = 1, RoleName = "Администратор" },
            new Role { RoleId = 2, RoleName = "Кадровик" },
            new Role { RoleId = 3, RoleName = "Руководитель" });
        db.Users.AddRange(
            new User { Login = AdminLogin, PasswordHash = PasswordService.Hash(AdminPassword), RoleId = 1, IsActive = true },
            new User { Login = HrLogin, PasswordHash = PasswordService.Hash(HrPassword), RoleId = 2, IsActive = true },
            new User { Login = ManagerLogin, PasswordHash = PasswordService.Hash(ManagerPassword), RoleId = 3, IsActive = true });
        db.Positions.AddRange(
            new Position { Title = "Менеджер по персоналу", Salary = 60000 },
            new Position { Title = "Программист", Salary = 100000 });
        db.VacationTypes.Add(new VacationType { TypeName = "Ежегодный оплачиваемый" });
        db.SaveChanges();

        var e1 = new Employee { FullName = "Орлов Сергей Викторович", BirthDate = new DateTime(1978, 2, 11), PassportNumber = "7801100001", Address = "г. Ярославль, пр-т Ленина, д. 15", Phone = "+79105550001", Education = "Высшее", IsActive = true };
        var e2 = new Employee { FullName = "Никитина Анна Дмитриевна", BirthDate = new DateTime(2001, 4, 25), PassportNumber = "7809100008", Address = "г. Ярославль, ул. Тургенева, д. 12", Phone = "+79105550008", Education = "Неоконченное высшее", IsActive = true };
        var e3 = new Employee { FullName = "Лебедев Артём Романович", BirthDate = new DateTime(1999, 8, 8), PassportNumber = "7812100011", Address = "г. Ярославль, ул. Некрасова, д. 27", Phone = "+79105550011", Education = "Среднее профессиональное", IsActive = true };
        db.Employees.AddRange(e1, e2, e3);
        db.SaveChanges();

        db.StaffMovements.AddRange(
            new StaffMovement { EmployeeId = e1.EmployeeId, PositionId = 1, MovementType = "Прием", MovementDate = new DateTime(2020, 3, 1), Reason = "Прием на работу" },
            new StaffMovement { EmployeeId = e2.EmployeeId, PositionId = 2, MovementType = "Прием", MovementDate = new DateTime(2023, 9, 1), Reason = "Прием на работу" },
            new StaffMovement { EmployeeId = e3.EmployeeId, PositionId = 2, MovementType = "Прием", MovementDate = new DateTime(2024, 2, 12), Reason = "Прием на работу" });
        db.SaveChanges();
    }
}
