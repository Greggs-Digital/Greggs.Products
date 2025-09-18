using System.Collections.Generic;
using System.Threading.Tasks;

namespace Greggs.Products.Api.DataAccess;

public interface IDataAccess<T>
{
    Task<IEnumerable<T>> List(int? pageStart, int? pageSize);
}