using System.ComponentModel.DataAnnotations;

namespace TaskManagementApp.Models
{
    public class TaskItem : BaseEntity
    {
        [Key]
        public Guid TaskId { get; set; }

        [StringLength(200)]
        public string TaskTitle { get; set; }

        [StringLength(1000)]
        public string TaskDescription { get; set; }

        public DateTime DueDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; }   

        [StringLength(500)]
        public string Remarks { get; set; }
    }
}
