namespace HRDepartment.Api.DTOs;

public class LoginDto
{
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
}

public class HireDto
{
    public string FullName { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public string PassportNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Education { get; set; } = "";
    public int PositionId { get; set; }
    public DateTime? HireDate { get; set; }
}

public class EmployeeUpdateDto
{
    public string FullName { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Education { get; set; } = "";
}

public class TransferDto
{
    public int PositionId { get; set; }
    public string Reason { get; set; } = "";
    public DateTime? TransferDate { get; set; }
}

public class DismissDto
{
    public string Reason { get; set; } = "";
    public DateTime? DismissDate { get; set; }
}

public class PositionDto
{
    public int PositionId { get; set; }
    public string Title { get; set; } = "";
    public decimal Salary { get; set; }
    public string? Requirements { get; set; }
}

public class VacationCreateDto
{
    public int EmployeeId { get; set; }
    public int VacationTypeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class UserCreateDto
{
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
    public int RoleId { get; set; }
}

public class UserUpdateDto
{
    public string? Password { get; set; }
    public int RoleId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class EmployeeListDto
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public string Phone { get; set; } = "";
    public string Education { get; set; } = "";
    public bool IsActive { get; set; }
    public int? PositionId { get; set; }
    public string? PositionTitle { get; set; }
}

public class MovementDto
{
    public int MovementId { get; set; }
    public string MovementType { get; set; } = "";
    public DateTime MovementDate { get; set; }
    public int PositionId { get; set; }
    public string PositionTitle { get; set; } = "";
    public string Reason { get; set; } = "";
}

public class VacationDto
{
    public int VacationId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public int VacationTypeId { get; set; }
    public string TypeName { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class EmployeeDetailsDto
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
    public List<MovementDto> Movements { get; set; } = new();
    public List<VacationDto> Vacations { get; set; } = new();
}

public class ReportItemDto
{
    public int MovementId { get; set; }
    public DateTime MovementDate { get; set; }
    public string EmployeeName { get; set; } = "";
    public string PositionTitle { get; set; } = "";
    public string MovementType { get; set; } = "";
    public string Reason { get; set; } = "";
}

public class ReportTotalsDto
{
    public int Total { get; set; }
    public int Hired { get; set; }
    public int Transferred { get; set; }
    public int Dismissed { get; set; }
}

public class ReportDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public List<ReportItemDto> Items { get; set; } = new();
    public ReportTotalsDto Totals { get; set; } = new();
}

public class UserListDto
{
    public int UserId { get; set; }
    public string Login { get; set; } = "";
    public int RoleId { get; set; }
    public string RoleName { get; set; } = "";
    public bool IsActive { get; set; }
}
