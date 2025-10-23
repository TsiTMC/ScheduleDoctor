using System.ComponentModel.DataAnnotations;

namespace ScheduleDoctor.Domain
{
    public class Status
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Caption { get; set; }
    }
}
