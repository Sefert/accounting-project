namespace DAL.App.DTO
{
    public class WareHouseDTO
    {
        public WareHouseDTO(int id, string name, string address, decimal amount)
        {
            Id = id;
            Name = name;
            Address = address;
            Amount = amount;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public decimal Amount { get; set; }
    }
}