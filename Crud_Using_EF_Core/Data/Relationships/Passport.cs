namespace Crud_Using_EF_Core.Data.Model
{
    public class Passport
    {
        public int PassportId { get; set; }
        public string? PassportNumber { get; set; }
        public string Place { get; set; } = null!;

        // Foreign Key
        public int EmployeeId { get; set; }

        // Navigation Property
        public Employee Employee { get; set; }
    }
}
