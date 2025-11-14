using System.ComponentModel.DataAnnotations;

namespace HMS.Models
{
    public class DepartmentClass
    {
        public int? DepartmentID { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [Display(Name = "Department Name")]
        public string DepartmentName { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public DateTime Created { get; set; }

        public DateTime Modified { get; set; }

        public int UserID { get; set; }
    }
    public class DepartmentDashboardViewModel
    {
        public int TotalDepartments { get; set; }
        public int ActiveDepartments { get; set; }
        public int InactiveDepartments { get; set; }
        public int NewThisMonth { get; set; }

        public List<RecentDepartment> RecentDepartments { get; set; } = new List<RecentDepartment>();
    }

    public class RecentDepartment
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}