using System.Data;

namespace Civis.Infrastructure.Interfaces
{
    public interface IMySqlConnectionFactory
    {
        IDbConnection Create();

    }
}
