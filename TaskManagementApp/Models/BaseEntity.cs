using System.ComponentModel.DataAnnotations;

namespace TaskManagementApp.Models
{
    public class BaseEntity
    {
        public DateTime? CreatedOn { get; set; }

        public DateTime? UpdatedOn { get; set; }

        public string? CreatedBy { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
