namespace Greggs.Products.DataAccess.Abstractions;

/// <summary>
/// This file was move to its own project, but the interface is still the same as before, we just want to be able to swap out the implementation of the data access layer without affecting the rest of the codebase.
/// </summary>
public interface IDataAccess<out T>
{
    IEnumerable<T> List(int? pageStart, int? pageSize);
}