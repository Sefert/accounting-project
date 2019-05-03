using System;
using Contracts.DAL.Base;

namespace DAL.App.DTO
{
    public class InvoiceDTO
    {
        public InvoiceDTO(int id, string invoiceNumber, DateTime invoiceDate, DateTime dueDate, decimal totalAmount, decimal taxationPercent, decimal discountPercent, bool transactionConfirmed, string invoicePath, string fileName)
        {
            Id = id;
            InvoiceNumber = invoiceNumber;
            InvoiceDate = invoiceDate;
            DueDate = dueDate;
            TotalAmount = totalAmount;
            TaxationPercent = taxationPercent;
            DiscountPercent = discountPercent;
            TransactionConfirmed = transactionConfirmed;
            InvoicePath = invoicePath;
            FileName = fileName;
        }

        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxationPercent { get; set; }
        public decimal DiscountPercent { get; set; }
        public Boolean TransactionConfirmed { get; set; }
        public string InvoicePath { get; set; }
        public string FileName { get; set; }
        
    }
}