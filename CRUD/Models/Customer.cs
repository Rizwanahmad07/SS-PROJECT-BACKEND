namespace CRUD.Models
{
    public class Customer
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Mobile { get; set; }

        public string? ImagePath { get; set; } // 🔥 store image name/path
    }
}