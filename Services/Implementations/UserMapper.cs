using FastNotes.Models.DTOs;
using FastNotes.Models.Entities;
using FastNotes.Services.Interfaces;
using Riok.Mapperly.Abstractions;

namespace FastNotes.Services.Implementations
{
    [Mapper]
    public partial class UserMapper : IBaseMapper<User, UserDTO>
    {
        public partial UserDTO ToDTO(User entity);
        public partial User ToEntity(UserDTO entity);
        public List<UserDTO> ToDTOs(List<User> entities) => entities.Select(ToDTO).ToList();
        public IQueryable<UserDTO> ToDTOsQueryable(IQueryable<User> entities) => entities.Select(entity => ToDTO(entity));
    }
}