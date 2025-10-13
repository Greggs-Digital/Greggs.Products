namespace Greggs.Products.Api.Models
{

    /// <summary>
    /// This is a small list of supported currencies, in a real world application this would be more comprehensive.
    /// 
    /// Note: For this test I will only be using GBP and EUR, the rest are here to show future expansion.
    /// </summary>
    public enum SupportedCurrencies
    {
        GBP,
        USD,
        EUR,
        JPY,
        AUD,
        CAD,
        CHF,
        CNY,
        SEK,
        NZD
    }
}