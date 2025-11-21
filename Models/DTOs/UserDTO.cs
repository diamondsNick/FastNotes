namespace FastNotes.Models.DTOs
{
    public class UserDTO
    {
        public long ID { get; set; }
        public required string Login { get; set; }
        public required string Password { get; set; }
    }
}
