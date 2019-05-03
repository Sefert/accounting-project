using System;
using Domain;

namespace DAL.App.DTO
{
    public class CompanyPersonDTO
    {
        public CompanyPersonDTO(int id, DateTime startDate, DateTime? endDate)
        {
            EndDate = endDate;
            StartDate = startDate;
            Id = id;
        }

        public int Id { get; set; }
        public DateTime StartDate { get; set; }        
        public DateTime? EndDate { get; set; }
        
    }
}