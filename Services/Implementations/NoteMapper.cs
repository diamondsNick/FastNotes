using FastNotes.Models.DTOs;
using FastNotes.Models.Entities;
using FastNotes.Services.Interfaces;
using Riok.Mapperly.Abstractions;

namespace FastNotes.Services.Implementations
{
    [Mapper]
    public partial class NoteMapper : IBaseMapper<Note, NoteDTO>
    {
        public partial NoteDTO ToDTO(Note entity);
        public partial Note ToEntity(NoteDTO entity);
        public List<NoteDTO> ToDTOs(List<Note> entities) => entities.Select(ToDTO).ToList();
        public IQueryable<NoteDTO> ToDTOsQueryable(IQueryable<Note> entities) => entities.Select(entity => ToDTO(entity));
    }
}
