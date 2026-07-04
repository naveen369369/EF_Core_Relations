using Crud_Using_EF_Core.Data.Relationships;

namespace Crud_Using_EF_Core.Data.Model
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string ?Name { get; set; }

        // Foreign Key
        public int DepartmentId { get; set; } 


        // Navigation Property
        public Passport Passport { get; set; }
        public Department Department { get; set; }

        public ICollection<Courses> Courses = new List<Courses>();
    }
}
