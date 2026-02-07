using System;
namespace AuditForm.Models
{
    public class AuditFormEntity
    {
        public int Id { get; set; }
        public string EName { get; set; }
        public string EId { get; set; }
        public string Dep { get; set; }
        public string Process { get; set; }
        public string Risk { get; set; }
        public string Remarks { get; set; }
        public bool Access { get; set; }
        public bool IsSubmitted { get; set; }
        public DateTime SubmittedTime { get; set; }
    }
}
