using System;

namespace DAL.App.DTO
{
    public class TransactionDTO
    {
        public TransactionDTO(int id, DateTime transactionDate)
        {
            Id = id;
            TransactionDate = transactionDate;
        }

        public int Id { get; set; }
        public DateTime TransactionDate { get; set; } 
    }
}