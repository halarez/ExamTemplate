
using Exam.DAL.Models;

namespace Exam.BLL.Interfaces
{
    public interface IRegisterService
    {
        Task<List<Register>> GetAll();
        Task<Register?> GetById(int id);
        Task<Register> Add(Register register);
        Task<bool> Update(int id, Register register);
        Task<bool> Delete(int id);
    }
}
