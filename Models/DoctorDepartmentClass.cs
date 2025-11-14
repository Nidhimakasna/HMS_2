
using System.ComponentModel.DataAnnotations;

namespace HMS.Models
{
    public class DoctorDepartmentClass
    {
        public int DoctorDepartmentID { get; set; }

        [Required(ErrorMessage = "Please select a doctor")]
        public int? DoctorID { get; set; }

        [Required(ErrorMessage = "Please select a department")]
        public int? DepartmentID { get; set; }

        public string? DepartmentName { get; set; }

        public DateTime? Created { get; set; }
        public DateTime? Modified { get; set; }

        public int UserID { get; set; }
    }
}
