namespace HRDepartment.Api.Models;

public class Role
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = "";
    public ICollection<User> Users { get; set; } = new List<User>();
}

public class User
{
    public int UserId { get; set; }
    public string Login { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public int RoleId { get; set; }
    public bool IsActive { get; set; } = true;
    public Role? Role { get; set; }
}

public class Position
{
    public int PositionId { get; set; }
    public string Title { get; set; } = "";
    public decimal Salary { get; set; }
    public string? Requirements { get; set; }
    public ICollection<StaffMovement> Movements { get; set; } = new List<StaffMovement>();
}

public class Employee
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public string PassportNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Education { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public ICollection<StaffMovement> Movements { get; set; } = new List<StaffMovement>();
    public ICollection<Vacation> Vacations { get; set; } = new List<Vacation>();
}

public class StaffMovement
{
    public int MovementId { get; set; }
    public int EmployeeId { get; set; }
    public int PositionId { get; set; }
    public string MovementType { get; set; } = "";
    public DateTime MovementDate { get; set; }
    public string Reason { get; set; } = "";
    public Employee? Employee { get; set; }
    public Position? Position { get; set; }
}

public class VacationType
{
    public int VacationTypeId { get; set; }
    public string TypeName { get; set; } = "";
    public ICollection<Vacation> Vacations { get; set; } = new List<Vacation>();
}

public class Vacation
{
    public int VacationId { get; set; }
    public int EmployeeId { get; set; }
    public int VacationTypeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Employee? Employee { get; set; }
    public VacationType? VacationType { get; set; }
}
