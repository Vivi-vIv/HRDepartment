using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace HRDepartment.Tests;

public class ApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public ApiTests(ApiFactory factory) => _factory = factory;

    private async Task<HttpClient> ClientAsync(string login, string password)
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/Auth/login", new { login, password });
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var token = doc.RootElement.GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private static object NewEmployee(string passport, DateTime birthDate) => new
    {
        fullName = "Иванов Иван Иванович",
        birthDate,
        passportNumber = passport,
        address = "г. Ярославль, ул. Свободы, 1",
        phone = "+7 (999) 123-45-67",
        education = "Высшее",
        positionId = 1,
        hireDate = DateTime.Today
    };

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/Auth/login",
            new { login = ApiFactory.AdminLogin, password = ApiFactory.AdminPassword });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(string.IsNullOrWhiteSpace(doc.RootElement.GetProperty("token").GetString()));
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/Auth/login",
            new { login = ApiFactory.AdminLogin, password = "wrong-password" });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetEmployees_WithoutToken_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/Employees");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Hire_ValidData_Returns201()
    {
        var client = await ClientAsync(ApiFactory.HrLogin, ApiFactory.HrPassword);
        var response = await client.PostAsJsonAsync("/api/Employees/hire",
            NewEmployee("1234567890", new DateTime(1995, 5, 12)));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var created = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var id = created.RootElement.GetProperty("employeeId").GetInt32();

        var card = await client.GetAsync($"/api/Employees/{id}");
        Assert.Equal(HttpStatusCode.OK, card.StatusCode);
        using var doc = JsonDocument.Parse(await card.Content.ReadAsStringAsync());
        Assert.True(doc.RootElement.GetProperty("isActive").GetBoolean());
        var movements = doc.RootElement.GetProperty("movements");
        Assert.Equal(1, movements.GetArrayLength());
        Assert.Equal("Прием", movements[0].GetProperty("movementType").GetString());
    }

    [Fact]
    public async Task Hire_DuplicatePassport_Returns409()
    {
        var client = await ClientAsync(ApiFactory.HrLogin, ApiFactory.HrPassword);
        var response = await client.PostAsJsonAsync("/api/Employees/hire",
            NewEmployee("7801100001", new DateTime(1995, 5, 12)));
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Hire_Underage_Returns400()
    {
        var client = await ClientAsync(ApiFactory.HrLogin, ApiFactory.HrPassword);
        var response = await client.PostAsJsonAsync("/api/Employees/hire",
            NewEmployee("1111222233", DateTime.Today.AddYears(-17)));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Hire_AsManager_Returns403()
    {
        var client = await ClientAsync(ApiFactory.ManagerLogin, ApiFactory.ManagerPassword);
        var response = await client.PostAsJsonAsync("/api/Employees/hire",
            NewEmployee("4444555566", new DateTime(1995, 5, 12)));
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Dismiss_SetsInactiveAndAddsMovement()
    {
        var client = await ClientAsync(ApiFactory.HrLogin, ApiFactory.HrPassword);
        var list = await client.GetAsync("/api/Employees?search=Лебедев");
        using var listDoc = JsonDocument.Parse(await list.Content.ReadAsStringAsync());
        var id = listDoc.RootElement[0].GetProperty("employeeId").GetInt32();

        var response = await client.PostAsJsonAsync($"/api/Employees/{id}/dismiss",
            new { reason = "По собственному желанию" });
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var card = await client.GetAsync($"/api/Employees/{id}");
        using var doc = JsonDocument.Parse(await card.Content.ReadAsStringAsync());
        Assert.False(doc.RootElement.GetProperty("isActive").GetBoolean());
        Assert.Equal("Увольнение",
            doc.RootElement.GetProperty("movements")[0].GetProperty("movementType").GetString());
    }

    [Fact]
    public async Task Vacation_Overlap_Returns409()
    {
        var client = await ClientAsync(ApiFactory.HrLogin, ApiFactory.HrPassword);
        var list = await client.GetAsync("/api/Employees?search=Никитина");
        using var listDoc = JsonDocument.Parse(await list.Content.ReadAsStringAsync());
        var id = listDoc.RootElement[0].GetProperty("employeeId").GetInt32();

        var first = await client.PostAsJsonAsync("/api/Vacations", new
        {
            employeeId = id, vacationTypeId = 1,
            startDate = new DateTime(2027, 7, 1), endDate = new DateTime(2027, 7, 14)
        });
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await client.PostAsJsonAsync("/api/Vacations", new
        {
            employeeId = id, vacationTypeId = 1,
            startDate = new DateTime(2027, 7, 10), endDate = new DateTime(2027, 7, 20)
        });
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Report_ReturnsMovementsAndTotals()
    {
        var client = await ClientAsync(ApiFactory.ManagerLogin, ApiFactory.ManagerPassword);
        var response = await client.GetAsync("/api/Reports/movements?from=2000-01-01&to=2100-01-01");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var items = doc.RootElement.GetProperty("items");
        var totals = doc.RootElement.GetProperty("totals");
        Assert.True(items.GetArrayLength() >= 3);
        Assert.Equal(items.GetArrayLength(), totals.GetProperty("total").GetInt32());
    }
}
