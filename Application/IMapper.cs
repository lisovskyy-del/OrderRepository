using System.Data;

namespace Application
{
    public interface IMapper<TEntity>
    {
        TEntity FromReader(IDataReader reader);
    }
}
