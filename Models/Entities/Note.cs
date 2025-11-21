using FastNotes.Services.Implementations;
using FastNotes.Services.Interfaces;

namespace FastNotes.Models.Entities
{
    public class Note : IEntity
    {
        public long ID { get; set; }
        public long UserID { get; set; }
        public required string Name { get; set; }
        public required string Content { get; set; }
        public User User { get; set; }
    }
}
