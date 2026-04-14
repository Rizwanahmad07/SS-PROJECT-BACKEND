namespace CRUD.Models
{
    public class District
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // 🔹 Foreign Keys
        public int CountryId { get; set; }
        public int StateId { get; set; }

        // 🔹 Navigation (optional)
        public Country? Country { get; set; }
        public State? State { get; set; }
    }
}