using Domain;

namespace DAL.App.DTO
{
    public class CommodityDTO
    {
        public CommodityDTO(string itemName, decimal netValue, string unitType, int id)
        {
            Id = id;
            ItemName = itemName;
            NetValue = netValue;
            UnitType = unitType;
        }

        public int Id { get; set; }
        public string ItemName { get; set; }
        public decimal NetValue { get; set; }
        public string UnitType { get; set; }
    }
}