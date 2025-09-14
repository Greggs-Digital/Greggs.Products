// DataAccess/ProductAccess.cs
using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Models;

namespace Greggs.Products.Api.DataAccess
{
    // Pretend this hits a database; in-memory for demo
    public class ProductAccess : IDataAccess<Product>
    {
        private static readonly List<Product> ProductDatabase = new();
        private static int _nextId = 1;

        public ProductAccess()
        {
            if (!ProductDatabase.Any())
            {
                Seed();
            }
        }

        private void Seed()
        {
            var seed = new[]
            {
                new Product { Id = _nextId++, Name = "Sausage Roll", PriceInPounds = 1.00m, IsActive = true },
                new Product { Id = _nextId++, Name = "Vegan Sausage Roll", PriceInPounds = 1.10m, IsActive = true },
                new Product { Id = _nextId++, Name = "Steak Bake", PriceInPounds = 1.20m, IsActive = true },
                new Product { Id = _nextId++, Name = "Yum Yum", PriceInPounds = 0.70m, IsActive = true },
                new Product { Id = _nextId++, Name = "Pink Jammie", PriceInPounds = 0.50m, IsActive = true },
                new Product { Id = _nextId++, Name = "Mexican Baguette", PriceInPounds = 2.10m, IsActive = true },
                new Product { Id = _nextId++, Name = "Bacon Sandwich", PriceInPounds = 1.95m, IsActive = true },
                new Product { Id = _nextId++, Name = "Coca Cola", PriceInPounds = 1.20m, IsActive = true }
            };
            ProductDatabase.AddRange(seed);
        }

        public IEnumerable<Product> List(int? pageStart, int? pageSize)
        {
            var query = ProductDatabase.Where(p => p.IsActive)
                                       .OrderByDescending(p => p.Id) 
                                       .AsQueryable();

            if (pageStart.HasValue) query = query.Skip(pageStart.Value);
            if (pageSize.HasValue) query = query.Take(pageSize.Value);

            return query.ToList();
        }

        public int Count() => ProductDatabase.Count(p => p.IsActive);

        public Product Get(int id) => ProductDatabase.FirstOrDefault(p => p.Id == id && p.IsActive);

        public Product Create(Product item)
        {
            item.Id = _nextId++;
            item.IsActive = true;
            ProductDatabase.Add(item);
            return item;
        }

        public bool Update(Product item)
        {
            var existing = ProductDatabase.FirstOrDefault(p => p.Id == item.Id && p.IsActive);
            if (existing == null) return false;
            existing.Name = item.Name;
            existing.PriceInPounds = item.PriceInPounds;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = ProductDatabase.FirstOrDefault(p => p.Id == id && p.IsActive);
            if (existing == null) return false;
            existing.IsActive = false; // soft delete
            return true;
        }

        public IEnumerable<Product> Search(string name, decimal? minPrice, decimal? maxPrice, int? pageStart, int? pageSize)
        {
            IEnumerable<Product> query = ProductDatabase.Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            if (minPrice.HasValue)
                query = query.Where(p => p.PriceInPounds >= minPrice.Value);
            if (maxPrice.HasValue)
                query = query.Where(p => p.PriceInPounds <= maxPrice.Value);

            query = query.OrderByDescending(p => p.Id);

            if (pageStart.HasValue) query = query.Skip(pageStart.Value);
            if (pageSize.HasValue) query = query.Take(pageSize.Value);

            return query.ToList();
        }

        public int SearchCount(string name, decimal? minPrice, decimal? maxPrice)
        {
            IEnumerable<Product> query = ProductDatabase.Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            if (minPrice.HasValue)
                query = query.Where(p => p.PriceInPounds >= minPrice.Value);
            if (maxPrice.HasValue)
                query = query.Where(p => p.PriceInPounds <= maxPrice.Value);

            return query.Count();
        }
    }
}
