using Domain;

namespace DAL.App.DTO
{
    public class BankDTO //btw REST and CLIENT
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Account { get; set; }
        public string Iban { get; set; } 
        public string SwiftBic { get; set; }

        public BankDTO(int id, string name, string account, string iban, string swiftBic)
        {
            Id = id;
            Name = name;
            Account = account;
            Iban = iban;
            SwiftBic = swiftBic;
        }

        public BankDTO()
        {
        }
    }
}