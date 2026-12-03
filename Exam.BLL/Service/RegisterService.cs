
using Exam.BLL.Interfaces;
using Exam.DAL.Models;
using Exam.DAL.Repositories;

namespace Exam.BLL.Services
{
    public class RegisterService : IRegisterService
    {
        private readonly IRegisterRepository _repository;

        public RegisterService(IRegisterRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Register>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<Register?> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<Register> Add(Register register)
        {
            await _repository.Add(register);
            await _repository.Save();

            return await _repository.GetById(register.RegisterID)
                   ?? register;
        }

        public async Task<bool> Update(int id, Register updatedRegister)
        {
            var register = await _repository.GetById(id);

            if (register == null)
                return false;

            register.StudentID = updatedRegister.StudentID;
            register.CourseID = updatedRegister.CourseID;
            register.SemesterID = updatedRegister.SemesterID;
            register.RegistrationDate = updatedRegister.RegistrationDate;
            register.Grade = updatedRegister.Grade;

            _repository.Update(register);
            await _repository.Save();

            return true;
        }

        public async Task<bool> Delete(int id)
        {
            var register = await _repository.GetById(id);

            if (register == null)
                return false;

            _repository.Delete(register);
            await _repository.Save();

            return true;
        }
    }
}
