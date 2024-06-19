using System.Collections.Generic;

namespace Greggs.Products.Api.Interfaces;

public interface IDataAccess<out T>
{
    IEnumerable<T> List(int? pageStart, int? pageSize);
}