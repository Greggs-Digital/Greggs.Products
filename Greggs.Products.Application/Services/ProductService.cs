using Greggs.Products.Application.Abstractions.Interfaces;
using Greggs.Products.Application.Abstractions.Types;
using Greggs.Products.Application.DataTransferObjects;
using Greggs.Products.DataAccess.Abstractions;
using Greggs.Products.Domain.Models;
using Greggs.Products.Infrastructure.Abstractions;
using Microsoft.Extensions.Logging;

namespace Greggs.Products.Application.Services;

/// <summary>
/// This is the implementation of the IProductService interface. It can be exchanged for a different implementation in the future if required
/// The data access layer has been injected here and the class is used for orchestration of the data to be presented to the controller
/// DTO's have been created to allow for transformation of the data from the domain model to the format required by the controller.
/// Logging has been added to the service to allow for better observability of the service, this will allow us to see when the service is being called and with what parameters,
/// </summary>
public class ProductService: IProductService
{
    private readonly IDataAccess<Product> _productRepository;
    private readonly ICurrencyExchangeService currencyExchangeService;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        ILogger<ProductService> logger,
        IDataAccess<Product> productRepository,
        ICurrencyExchangeService currencyExchangeService)
    {
        this._productRepository = productRepository;
        this.currencyExchangeService = currencyExchangeService;
        this._logger = logger;
    }

    public IEnumerable<IProduct> GetLatestProducts(int? pageStart, int? pageSize)
    {
        try
        {
            this._logger.LogInformation("{class} - {name} - Getting latest products with pageStart: {PageStart} and pageSize: {PageSize}", nameof(ProductService), nameof(GetLatestProducts), pageStart, pageSize);
            IEnumerable<Product> productPage = this._productRepository.List(pageStart, pageSize);
            return productPage.Select(p => ProductDto.CreateNewFromDomainModelWithExchangeRate(p, 1.0m));
        } 
        catch (Exception ex)
        {
            this._logger.LogError(ex, "{class} - {name} - An error occurred while getting latest products with pageStart: {PageStart} and pageSize: {PageSize}", nameof(ProductService), nameof(GetLatestProducts), pageStart, pageSize);
            throw;
        }
    }

    public IEnumerable<IProduct> GetLatestProductsInEuros(int pageStart, int pageSize)
    {
        try
        {
            this._logger.LogInformation("{class} - {name} - Getting latest products in euros with pageStart: {PageStart} and pageSize: {PageSize}", nameof(ProductService), nameof(GetLatestProductsInEuros), pageStart, pageSize);
            IEnumerable<Product> productPage = this._productRepository.List(pageStart, pageSize);
            return productPage.Select(p => ProductDto.CreateNewFromDomainModelWithExchangeRate(p, currencyExchangeService.GetExchangeRate("GBP", "EURO")));
        } 
        catch (Exception ex)
        {
            this._logger.LogError(ex, "{class} - {name} - An error occurred while getting latest products in euros with pageStart: {PageStart} and pageSize: {PageSize}", nameof(ProductService), nameof(GetLatestProductsInEuros), pageStart, pageSize);
            throw;
        }
    }
}
