
namespace Exam.DAL.Models
{
    public class Register
    {
        public int RegisterID { get; set; }

        public int StudentID { get; set; }
        public Student Student { get; set; }

        public int CourseID { get; set; }
        public Course Course { get; set; }

        public int SemesterID { get; set; }
        public Semester Semester { get; set; }

        public DateTime RegistrationDate { get; set; }
        public decimal? Grade { get; set; }
    }
}
