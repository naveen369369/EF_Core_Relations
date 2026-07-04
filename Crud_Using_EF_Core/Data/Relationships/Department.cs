using Crud_Using_EF_Core.Data.Model;

namespace Crud_Using_EF_Core.Data.Relationships
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;


        // Navigation Property
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
