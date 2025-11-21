using FastNotes.Data;
using FastNotes.Models.DTOs;
using FastNotes.Models.Entities;
using FastNotes.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FastNotes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseController<User, long, UserDTO>
    {
        public UserController(ApiDbContext dbContext, IBaseMapper<User, UserDTO> mapper) : base(dbContext, mapper)
        {
        }
    }
}
