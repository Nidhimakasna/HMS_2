using System;
using System.ComponentModel.DataAnnotations;

namespace HMS.Models
{
    public class PatientClass
    {
        public int? PatientID { get; set; }

        [Required(ErrorMessage = "Patient Name is required")]
        [StringLength(50, ErrorMessage = "Patient Name cannot exceed 50 characters")]
        public string PatientName { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [StringLength(10, ErrorMessage = "Phone number cannot exceed 10 characters")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(50, ErrorMessage = "City cannot exceed 50 characters")]
        public string City { get; set; }

        [Required(ErrorMessage = "State is required")]
        [StringLength(50, ErrorMessage = "State cannot exceed 50 characters")]
        public string State { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }

        [Required(ErrorMessage = "UserID is required")]
        public int UserID { get; set; }
    }

    public class PatientDashboardViewModel
    {
        public int TotalPatients { get; set; }
        public int ActivePatients { get; set; }
        public int DischargedPatients { get; set; }
        public int NewThisMonth { get; set; }
        public List<RecentPatient> RecentPatients { get; set; } = new List<RecentPatient>();
    }

    public class RecentPatient
    {
        public int PatientID { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public DateTime RegistrationDate { get; set; }
    }

}
