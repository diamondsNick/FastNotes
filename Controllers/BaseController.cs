using FastNotes.Data;
using FastNotes.Services.Implementations;
using FastNotes.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FastNotes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController<TEntity, TKey, TDTO> : ControllerBase
        where TEntity : class, IEntity
        where TDTO : class
    {
        protected readonly ApiDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;
        protected readonly IBaseMapper<TEntity, TDTO> _mapper;

        public BaseController(ApiDbContext dbContext, IBaseMapper<TEntity, TDTO> mapper)
        {
            _context = dbContext;
            _dbSet = dbContext.Set<TEntity>();
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IEnumerable<TDTO>> GetEntities()
        {
            List<TEntity> data = await _dbSet.ToListAsync();
            var res = _mapper.ToDTOs(data);
            return res;
        }
        [HttpGet("{ID:long}")]
        public async Task<ActionResult<TDTO>> GetEntities(long ID)
        {
            var data = await _dbSet.FirstOrDefaultAsync(e => e.ID == ID);
            var res = _mapper.ToDTO(data);
            if (res == null) return NotFound("Entity was not found");
            return res;
        }
    }
}
