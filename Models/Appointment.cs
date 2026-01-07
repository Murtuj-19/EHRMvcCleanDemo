using System.ComponentModel.DataAnnotations;

 

namespace EHRMvcCleanDemo.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Appointment date is required.")]
        public DateTime AppointmentDate { get; set; }

        public int DurationMinutes { get; set; }

        [Required(ErrorMessage = "Reason for visit is required.")]
        [MinLength(5, ErrorMessage = "Reason must be at least 5 characters long.")]
        public string ReasonForVisit { get; set; } = string.Empty;

        public string Status { get; set; } = "Scheduled";

        public string? Notes { get; set; }

        public DateTime? CreatedDate { get; set; } =DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
    }
}
