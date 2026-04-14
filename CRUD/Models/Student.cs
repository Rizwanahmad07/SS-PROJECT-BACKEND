namespace CRUD.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string? FirstName { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }

        public int CountryId { get; set; }
        public int StateId { get; set; }
        public int DistrictId { get; set; }

        public string? Gender { get; set; }

        // Navigation properties MUST be nullable
        public Country? Country { get; set; }
        public State? State { get; set; }
        public District? District { get; set; }
    }
}
