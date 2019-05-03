namespace DAL.App.DTO
{
    public class StatementSheetDTO
    {
        public StatementSheetDTO(int id, string tally, string transactionCode)
        {
            Id = id;
            Tally = tally;
            TransactionCode = transactionCode;
        }

        public int Id { get; set; }
        public string Tally { get; set; }
        public string TransactionCode { get; set; }
    }
}