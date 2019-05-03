namespace DAL.App.DTO
{
    public class StatementReportDTO
    {
        public StatementReportDTO(int id, decimal total)
        {
            Id = id;
            Total = total;
        }

        public int Id { get; set; }
        public decimal Total { get; set; }
    }
}