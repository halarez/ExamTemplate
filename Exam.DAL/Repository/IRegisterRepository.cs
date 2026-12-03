
using Exam.DAL.Models;

namespace Exam.DAL.Repositories
{
    public interface IRegisterRepository
    {
        Task<List<Register>> GetAll();
        Task<Register?> GetById(int id);
        Task Add(Register register);
        void Update(Register register);
        void Delete(Register register);
        Task Save();
    }
}
