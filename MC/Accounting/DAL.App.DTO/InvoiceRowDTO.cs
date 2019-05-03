namespace DAL.App.DTO
{
    public class InvoiceRowDTO
    {
        public InvoiceRowDTO(int id, string itemName, decimal netValue, string unitType, string discountPercent, decimal amount)
        {
            Id = id;
            ItemName = itemName;
            NetValue = netValue;
            UnitType = unitType;
            DiscountPercent = discountPercent;
            Amount = amount;
        }

        public int Id { get; set; }
        public string ItemName { get; set; }
        public decimal NetValue { get; set; }
        public string UnitType { get; set; }
        public string DiscountPercent { get; set; }
        public decimal Amount { get; set; }       
    }
}