namespace Crud_Using_EF_Core.Data.Model
{
    public class StudentDetails
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string ?Phone { get; set; }
        public string CompleteName { get; set; } = null!;
       

    }
}
