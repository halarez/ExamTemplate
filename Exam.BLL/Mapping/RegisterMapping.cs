
using Exam.DAL.Models;
using Exam.BLL.DTOs;

namespace Exam.BLL.Mapping
{
    public static class RegisterMapping
    {
        public static Register ToEntity(RegisterRequestDto dto)
        {
            return new Register
            {
                StudentID = dto.StudentID,
                CourseID = dto.CourseID,
                SemesterID = dto.SemesterID,
                RegistrationDate = dto.RegistrationDate,
                Grade = dto.Grade
            };
        }

        public static RegisterResponseDto ToResponseDto(
            Register register)
        {
            return new RegisterResponseDto
            {
                RegisterID = register.RegisterID,

                StudentID = register.StudentID,
                StudentName = register.Student?.FirstName
                    + " " + register.Student?.LastName,

                CourseID = register.CourseID,
                CourseName = register.Course?.CourseName,

                SemesterID = register.SemesterID,
                SemesterName = register.Semester?.SemesterName,

                RegistrationDate = register.RegistrationDate,
                Grade = register.Grade
            };
        }
    }
}
