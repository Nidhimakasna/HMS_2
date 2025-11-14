using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HMS.Models
{
    public class Appointmentclass
    {
        public int AppointmentID { get; set; }

        [Required(ErrorMessage = "Doctor is required")]
        public int DoctorID { get; set; }

        [Required(ErrorMessage = "Patient is required")]
        public int PatientID { get; set; }

        [Required(ErrorMessage = "User is required")]
        public int UserID { get; set; }

        [Required(ErrorMessage = "Appointment Date is required")]
        public DateTime? AppointmentDate { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [StringLength(100)]
        public string AppointmentStatus { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500)]
        public string Description { get; set; }


        [Required(ErrorMessage = "SpecialRemark  is required")]

        [StringLength(300)]
        public string SpecialRemarks { get; set; }

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }

        [Required(ErrorMessage = " TotalConsultedAmount is required")]

        public decimal ? TotalConsultedAmount { get; set; }

        // Dropdowns
        public List<SelectListItem> DoctorList { get; set; } = new();
        public List<SelectListItem> PatientList { get; set; } = new();
        public List<SelectListItem> UserList { get; set; } = new();
    }


    public class AppointmentDashboardViewModel
    {
        public int TotalAppointments { get; set; }
        public int Upcoming { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }

        public List<RecentAppointment> RecentAppointments { get; set; } = new List<RecentAppointment>();
    }

    public class RecentAppointment
    {
        public int AppointmentID { get; set; }
        public string Name { get; set; }
        public string PatientName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
    }



}