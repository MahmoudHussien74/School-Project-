using Microsoft.AspNetCore.Mvc;
using SchoolProject.Api.Bases;
using SchoolProject.Core.Features.Students.Commands.Query;
using SchoolProject.Core.Features.Students.Queries.Models;
using SchoolProject.Core.Features.Students.Queries.Query;

namespace SchoolProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController() : AppController
    {
        [HttpGet("")]
        public async Task<IActionResult> GetAllAsync()
        {
            var response =await _Mediator.Send(new GetStudentsQuery());
            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            return NewResult(await _Mediator.Send(new GetQuery(id)));
        }

        [HttpPost("")]
        public async Task<IActionResult> AddAsync([FromBody] AddStudentCommand request)
        {
            var response = await _Mediator.Send(request);
            return Ok(response);
        }
    }
}
