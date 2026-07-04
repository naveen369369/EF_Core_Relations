using Crud_Using_EF_Core.Data.Model;

namespace Crud_Using_EF_Core.Data.Relationships
{
    public class Courses
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = null!;

        public ICollection<Employee> Employees = new List<Employee>();
    }
}
