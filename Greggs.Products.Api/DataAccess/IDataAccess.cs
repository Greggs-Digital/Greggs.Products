using System.Collections.Generic;

namespace Greggs.Products.Api.DataAccess;

public interface IDataAccess<T>
{
    IEnumerable<T> List(int? pageStart, int? pageSize);
    int Count();
    T Get(int id);
    T Create(T item);
    bool Update(T item);
    bool Delete(int id); // hard or soft delete based on implementation
    IEnumerable<T> Search(string name, decimal? minPrice, decimal? maxPrice, int? pageStart, int? pageSize);
    int SearchCount(string name, decimal? minPrice, decimal? maxPrice);

}