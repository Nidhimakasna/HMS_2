
namespace HMS.Models
{
    public class AppointmentChartData
    {
        public string AppointmentStatus { get; set; }
        public int Count { get; set; }
    }

    public class DashboardClass
    {
        public int PatientCount { get; set; }
        public int DoctorCount { get; set; }
        public int AppointmentCount { get; set; }
        public int DepartmentCount { get; set; }

        public List<AppointmentChartData> ChartData { get; set; } = new List<AppointmentChartData>();

        public List<string> DeptLabels { get; set; } = new List<string>();
        public List<int> DeptData { get; set; } = new List<int>();
    }
}
