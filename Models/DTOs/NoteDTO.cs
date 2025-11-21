namespace FastNotes.Models.DTOs
{
    public class NoteDTO
    {
        public long ID { get; set; }
        public long UserID { get; set; }
        public required string Name { get; set; }
        public required string Content { get; set; }
    }
}
