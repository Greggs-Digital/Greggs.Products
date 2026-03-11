using System;
using System.Collections.Generic;
using System.Linq;
using Greggs.Products.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Greggs.Products.Application.Abstractions.Interfaces;
using Greggs.Products.Application.Abstractions.Types;

namespace Greggs.Products.Api.Controllers;

/// <summary>
/// Injected a new service here, IProduct service, this handle orchestration as this should not be peformed by the controller layer. This allows for injection of different implementations in the future.
/// Renamed the route for the api to api/products to allow for extension of the api for different routes in the future.
/// Added logging to the controller to allow for better observability of the api, this will allow us to see when the api is being called and with what parameters, 
/// this will be useful for debugging and monitoring the api in production.
/// I've added some try catches and returned some status codes to prevent crashes and inform consumers
/// </summary>

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    private readonly IProductService _productService;

    public ProductController(
        ILogger<ProductController> logger,
        IProductService productService)
    {
        _logger = logger;
        this._productService = productService;
    }

    [HttpGet("latest")]
    public ActionResult<IEnumerable<ProductViewModel>> GetLatestProducts(int pageStart = 0, int pageSize = 5)
    {
        try
        {
            this._logger.LogInformation("{class} - {name} - Getting latest products with pageStart: {PageStart} and pageSize: {PageSize}", nameof(ProductController), nameof(GetLatestProducts), pageStart, pageSize);
            IEnumerable<IProduct> products = this._productService.GetLatestProducts(pageStart, pageSize);
            return Ok(products.Select(p => ProductViewModel.CreateNew(p)));
        } 
        catch
        {
            this._logger.LogError("{class} - {name} - An error occurred while getting latest products with pageStart: {PageStart} and pageSize: {PageSize}", nameof(ProductController), nameof(GetLatestProducts), pageStart, pageSize);
            return StatusCode(500, "An error occurred while getting latest products");
        }
        
    }

    [HttpGet("latest/euros")]
    public ActionResult<IEnumerable<ProductViewModel>> GetLatestProductsInEuros(int pageStart = 0, int pageSize = 5)
    {
        try
        {
            this._logger.LogInformation("{class} - {name} - Getting latest products in euros with pageStart: {PageStart} and pageSize: {PageSize}", nameof(ProductController), nameof(GetLatestProducts), pageStart, pageSize);
            IEnumerable<IProduct> products = this._productService.GetLatestProductsInEuros(pageStart, pageSize);
            return Ok(products.Select(p => ProductViewModel.CreateNew(p)));
        }
        catch
        { 
            this._logger.LogError("{class} - {name} - An error occurred while getting latest products in euros with pageStart: {PageStart} and pageSize: {PageSize}", nameof(ProductController), nameof(GetLatestProducts), pageStart, pageSize);
            return StatusCode(500, "An error occurred while getting latest products in euros");
        }

    }
}