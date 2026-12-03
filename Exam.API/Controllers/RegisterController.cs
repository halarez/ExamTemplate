
using Exam.BLL.Interfaces;
using Exam.BLL.Services;
using Exam.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace Exam.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly IRegisterService _service;

        public RegisterController(IRegisterService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetById(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Register register)
        {
            await _service.Add(register);
            return Ok(register);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Register register)
        {
            var result = await _service.Update(id, register);

            if (!result)
                return NotFound();

            return Ok("Updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);

            if (!result)
                return NotFound();

            return Ok("Deleted successfully");
        }
    }
}
