namespace FastNotes.Services.Interfaces
{
    public interface IBaseMapper<TEntity, TDTO>
    {
        public TDTO ToDTO(TEntity entity);

        public TEntity ToEntity(TDTO entity);

        public List<TDTO> ToDTOs(List<TEntity> entities);
        public IQueryable<TDTO> ToDTOsQueryable(IQueryable<TEntity> entities);
    }
}
