
using Microsoft.Win32;

namespace Exam.DAL.Models
{
    public class Semester
    {
        public int SemesterID { get; set; }
        public string SemesterName { get; set; }
        public string AcademicYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ICollection<Register> Registers { get; set; }
    }
}
