
namespace Exam.BLL.DTOs
{
    public class RegisterRequestDto
    {
        public int StudentID { get; set; }

        public int CourseID { get; set; }

        public int SemesterID { get; set; }

        public DateTime RegistrationDate { get; set; }

        public decimal? Grade { get; set; }
    }
}
