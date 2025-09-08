using System.Collections.Generic;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<ProductController> _logger;
        private readonly IProductService _service;

        public ProductController(ILogger<ProductController> logger, IProductService service)
        {
            _logger = logger;
            _service = service;
        }

        /// <summary>
        /// Returns products from the data access layer.
        /// Add ?currency=EUR to include Euro prices (1 GBP = 1.11 EUR).
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<ProductDto>> Get(
            [FromQuery] int? pageStart = 0,
            [FromQuery] int? pageSize = 5,
            [FromQuery] string? currency = null)
        {
            // Minimal validation (kept simple for the exercise)
            if (pageStart is < 0) return BadRequest("pageStart must be >= 0.");
            if (pageSize is <= 0) return BadRequest("pageSize must be > 0.");

            var products = _service.GetProducts(pageStart, pageSize, currency);
            return Ok(products);
        }
    }
}