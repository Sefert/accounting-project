using System;

namespace DAL.App.DTO
{
    public class FiscalYearDTO
    {
        public FiscalYearDTO(int id, string projectName, DateTime start, DateTime end)
        {
            Id = id;
            ProjectName = projectName;
            Start = start;
            End = end;
        }

        public int Id { get; set; }
        public string ProjectName { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}