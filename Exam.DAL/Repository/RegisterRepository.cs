
using Microsoft.EntityFrameworkCore;
using Exam.DAL.Data;
using Exam.DAL.Models;

namespace Exam.DAL.Repositories
{
    public class RegisterRepository : IRegisterRepository
    {
        private readonly AppDbContext _context;

        public RegisterRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Register>> GetAll()
        {
            return await _context.Registers
                .Include(r => r.Student)
                .Include(r => r.Course)
                .Include(r => r.Semester)
                .ToListAsync();
        }

        public async Task<Register?> GetById(int id)
        {
            return await _context.Registers
                .Include(r => r.Student)
                .Include(r => r.Course)
                .Include(r => r.Semester)
                .FirstOrDefaultAsync(r => r.RegisterID == id);
        }

        public async Task Add(Register register)
        {
            await _context.Registers.AddAsync(register);
        }

        public void Update(Register register)
        {
            _context.Registers.Update(register);
        }

        public void Delete(Register register)
        {
            _context.Registers.Remove(register);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
