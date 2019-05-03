using Domain;

namespace DAL.App.DTO
{
    public class CurrencyDTO
    {
        public CurrencyDTO(int id, string documentCurrency, string toBaseCurrency, decimal currencyRate)
        {
            Id = id;
            DocumentCurrency = documentCurrency;
            ToBaseCurrency = toBaseCurrency;
            CurrencyRate = currencyRate;
        }

        public int Id { get; set; }
        public string DocumentCurrency { get; set; }
        public string ToBaseCurrency { get; set; }
        public decimal CurrencyRate { get; set; }
    }
}