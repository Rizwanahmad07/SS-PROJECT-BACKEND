namespace CRUD.Models
{
    public class State
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // 🔹 Foreign Key
        public int CountryId { get; set; }

        // ❌ REMOVE this OR make it nullable
        public Country? Country { get; set; }
    }
}