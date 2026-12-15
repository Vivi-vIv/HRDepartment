using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HRDepartment.Wpf.Models;

namespace HRDepartment.Wpf.Services;

public class Empty { }

public class ApiResult<T>
{
    public bool Ok { get; private set; }
    public T? Data { get; private set; }
    public string Error { get; private set; } = "";
    public int Status { get; private set; }

    public static ApiResult<T> Success(T? data) => new() { Ok = true, Data = data };
    public static ApiResult<T> Fail(string error, int status = 0) => new() { Ok = false, Error = error, Status = status };
}

public static class Api
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var baseUrl = "https://localhost:7200/";
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (File.Exists(path))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.TryGetProperty("ApiBaseUrl", out var p) && !string.IsNullOrWhiteSpace(p.GetString()))
                    baseUrl = p.GetString()!;
            }
        }
        catch { /* используется адрес по умолчанию */ }
        if (!baseUrl.EndsWith("/")) baseUrl += "/";
        return new HttpClient { BaseAddress = new Uri(baseUrl), Timeout = TimeSpan.FromSeconds(30) };
    }

    private static async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string url, object? body = null)
    {
        try
        {
            using var request = new HttpRequestMessage(method, url);
            if (Session.Token != null)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Session.Token);
            if (body != null)
                request.Content = JsonContent.Create(body, body.GetType(), null, Json);

            using var response = await Http.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                if (typeof(T) == typeof(Empty) || string.IsNullOrWhiteSpace(text))
                    return ApiResult<T>.Success(default);
                return ApiResult<T>.Success(JsonSerializer.Deserialize<T>(text, Json));
            }
            return ApiResult<T>.Fail(ParseError(response.StatusCode, text), (int)response.StatusCode);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Fail("Подключение не установлено. Проверьте, что API запущен и адрес указан верно.");
        }
        catch (TaskCanceledException)
        {
            return ApiResult<T>.Fail("Превышено время ожидания ответа сервера.");
        }
        catch (JsonException)
        {
            return ApiResult<T>.Fail("Сервер вернул данные в неожиданном формате.");
        }
    }

    private static string ParseError(HttpStatusCode code, string text)
    {
        try
        {
            using var doc = JsonDocument.Parse(text);
            if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                doc.RootElement.TryGetProperty("error", out var err) && err.GetString() is { Length: > 0 } msg)
                return msg;
        }
        catch { /* тело не JSON */ }
        return code switch
        {
            HttpStatusCode.Unauthorized => "Требуется вход в систему.",
            HttpStatusCode.Forbidden => "Недостаточно прав для выполнения операции.",
            HttpStatusCode.BadRequest => "Проверьте правильность введённых данных.",
            HttpStatusCode.NotFound => "Запись не найдена.",
            _ => $"Ошибка сервера ({(int)code})."
        };
    }

    private static string Q(string name, string? value)
        => string.IsNullOrEmpty(value) ? "" : $"{name}={Uri.EscapeDataString(value)}&";

    // ---- Авторизация ----
    public static Task<ApiResult<LoginResult>> LoginAsync(string login, string password)
        => SendAsync<LoginResult>(HttpMethod.Post, "api/Auth/login", new { login, password });

    // ---- Сотрудники ----
    public static Task<ApiResult<List<EmployeeItem>>> GetEmployeesAsync(string? search, int? positionId, bool? active)
    {
        var url = "api/Employees?" + Q("search", search) + (positionId.HasValue ? $"positionId={positionId}&" : "")
                  + (active.HasValue ? $"active={active.Value.ToString().ToLower()}&" : "");
        return SendAsync<List<EmployeeItem>>(HttpMethod.Get, url.TrimEnd('&', '?'));
    }

    public static Task<ApiResult<EmployeeDetails>> GetEmployeeAsync(int id)
        => SendAsync<EmployeeDetails>(HttpMethod.Get, $"api/Employees/{id}");

    public static Task<ApiResult<HireResult>> HireAsync(object dto)
        => SendAsync<HireResult>(HttpMethod.Post, "api/Employees/hire", dto);

    public static Task<ApiResult<Empty>> UpdateEmployeeAsync(int id, object dto)
        => SendAsync<Empty>(HttpMethod.Put, $"api/Employees/{id}", dto);

    public static Task<ApiResult<Empty>> TransferAsync(int id, object dto)
        => SendAsync<Empty>(HttpMethod.Post, $"api/Employees/{id}/transfer", dto);

    public static Task<ApiResult<Empty>> DismissAsync(int id, object dto)
        => SendAsync<Empty>(HttpMethod.Post, $"api/Employees/{id}/dismiss", dto);

    // ---- Должности ----
    public static Task<ApiResult<List<PositionItem>>> GetPositionsAsync()
        => SendAsync<List<PositionItem>>(HttpMethod.Get, "api/Positions");

    public static Task<ApiResult<Empty>> CreatePositionAsync(object dto)
        => SendAsync<Empty>(HttpMethod.Post, "api/Positions", dto);

    public static Task<ApiResult<Empty>> UpdatePositionAsync(int id, object dto)
        => SendAsync<Empty>(HttpMethod.Put, $"api/Positions/{id}", dto);

    public static Task<ApiResult<Empty>> DeletePositionAsync(int id)
        => SendAsync<Empty>(HttpMethod.Delete, $"api/Positions/{id}");

    // ---- Отпуска ----
    public static Task<ApiResult<List<VacationTypeItem>>> GetVacationTypesAsync()
        => SendAsync<List<VacationTypeItem>>(HttpMethod.Get, "api/VacationTypes");

    public static Task<ApiResult<List<VacationItem>>> GetVacationsAsync(int? employeeId)
        => SendAsync<List<VacationItem>>(HttpMethod.Get,
            employeeId.HasValue ? $"api/Vacations?employeeId={employeeId}" : "api/Vacations");

    public static Task<ApiResult<Empty>> CreateVacationAsync(object dto)
        => SendAsync<Empty>(HttpMethod.Post, "api/Vacations", dto);

    public static Task<ApiResult<Empty>> DeleteVacationAsync(int id)
        => SendAsync<Empty>(HttpMethod.Delete, $"api/Vacations/{id}");

    // ---- Отчёт ----
    public static Task<ApiResult<ReportResult>> GetReportAsync(DateTime from, DateTime to)
        => SendAsync<ReportResult>(HttpMethod.Get,
            $"api/Reports/movements?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}");

    // ---- Пользователи ----
    public static Task<ApiResult<List<UserItem>>> GetUsersAsync()
        => SendAsync<List<UserItem>>(HttpMethod.Get, "api/Users");

    public static Task<ApiResult<Empty>> CreateUserAsync(object dto)
        => SendAsync<Empty>(HttpMethod.Post, "api/Users", dto);

    public static Task<ApiResult<Empty>> UpdateUserAsync(int id, object dto)
        => SendAsync<Empty>(HttpMethod.Put, $"api/Users/{id}", dto);
}