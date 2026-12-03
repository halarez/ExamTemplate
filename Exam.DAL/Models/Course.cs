
using Microsoft.Win32;

namespace Exam.DAL.Models
{
    public class Course
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public int CreditHours { get; set; }
        public string Department { get; set; }

        public ICollection<Register> Registers { get; set; }
    }
}
