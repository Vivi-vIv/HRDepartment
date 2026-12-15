using HRDepartment.Wpf.Services;

namespace HRDepartment.Wpf.Models;

public class LoginResult
{
    public string Token { get; set; } = "";
    public string Login { get; set; } = "";
    public string Role { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
}

public class HireResult
{
    public int EmployeeId { get; set; }
    public int MovementId { get; set; }
    public string Message { get; set; } = "";
}

public class EmployeeItem
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public string Phone { get; set; } = "";
    public string Education { get; set; } = "";
    public bool IsActive { get; set; }
    public int? PositionId { get; set; }
    public string? PositionTitle { get; set; }
    public string StatusText => IsActive ? "Работает" : "Уволен";
    public string BirthDateText => BirthDate.ToString("dd.MM.yyyy");
    public string PhoneText => InputMasks.FormatPhone(Phone);
}

public class MovementItem
{
    public int MovementId { get; set; }
    public string MovementType { get; set; } = "";
    public DateTime MovementDate { get; set; }
    public int PositionId { get; set; }
    public string PositionTitle { get; set; } = "";
    public string Reason { get; set; } = "";
    public string DateText => MovementDate.ToString("dd.MM.yyyy");
}

public class VacationItem
{
    public int VacationId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public int VacationTypeId { get; set; }
    public string TypeName { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string StartText => StartDate.ToString("dd.MM.yyyy");
    public string EndText => EndDate.ToString("dd.MM.yyyy");
}

public class EmployeeDetails
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public string PassportNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Education { get; set; } = "";
    public bool IsActive { get; set; }
    public int? PositionId { get; set; }
    public string? PositionTitle { get; set; }
    public List<MovementItem> Movements { get; set; } = new();
    public List<VacationItem> Vacations { get; set; } = new();
}

public class PositionItem
{
    public int PositionId { get; set; }
    public string Title { get; set; } = "";
    public decimal Salary { get; set; }
    public string? Requirements { get; set; }
    public string SalaryText => Salary == 0 ? "" : Salary.ToString("N0") + " руб.";
}

public class VacationTypeItem
{
    public int VacationTypeId { get; set; }
    public string TypeName { get; set; } = "";
}

public class ReportItem
{
    public int MovementId { get; set; }
    public DateTime MovementDate { get; set; }
    public string EmployeeName { get; set; } = "";
    public string PositionTitle { get; set; } = "";
    public string MovementType { get; set; } = "";
    public string Reason { get; set; } = "";
    public string DateText => MovementDate.ToString("dd.MM.yyyy");
}

public class ReportTotals
{
    public int Total { get; set; }
    public int Hired { get; set; }
    public int Transferred { get; set; }
    public int Dismissed { get; set; }
}

public class ReportResult
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public List<ReportItem> Items { get; set; } = new();
    public ReportTotals Totals { get; set; } = new();
}

public class UserItem
{
    public int UserId { get; set; }
    public string Login { get; set; } = "";
    public int RoleId { get; set; }
    public string RoleName { get; set; } = "";
    public bool IsActive { get; set; }
    public string StatusText => IsActive ? "Активна" : "Отключена";
}

public class RoleItem
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = "";
    public static List<RoleItem> All => new()
    {
        new RoleItem { RoleId = 1, RoleName = "Администратор" },
        new RoleItem { RoleId = 2, RoleName = "Кадровик" },
        new RoleItem { RoleId = 3, RoleName = "Руководитель" }
    };
}
