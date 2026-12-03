
namespace Exam.BLL.DTOs
{
    public class RegisterResponseDto
    {
        public int RegisterID { get; set; }

        public int StudentID { get; set; }
        public string StudentName { get; set; }

        public int CourseID { get; set; }
        public string CourseName { get; set; }

        public int SemesterID { get; set; }
        public string SemesterName { get; set; }

        public DateTime RegistrationDate { get; set; }

        public decimal? Grade { get; set; }
    }
}
