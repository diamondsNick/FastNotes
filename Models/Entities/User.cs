using FastNotes.Services.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace FastNotes.Models.Entities
{
    public class User : IEntity
    {
        public long ID { get; set; }
        public required string Login { get; set; }
        public required string Password { get; set; }
        public List<Note> Notes { get; set; }
    }
}
