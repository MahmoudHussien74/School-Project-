using Microsoft.AspNetCore.Mvc;
using SchoolProject.Api.Bases;
using SchoolProject.Core.Features.Students.Commands.Model;
using SchoolProject.Core.Features.Students.Commands.Query;
using SchoolProject.Core.Features.Students.Queries.Models;
using SchoolProject.Date.AppMetaData;
namespace SchoolProject.Api.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class StudentsController() : AppController
    {
        [HttpGet(Router.StudentRoute.List)]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await _Mediator.Send(new GetStudentsQuery());
            return Ok(response);
        }
        [HttpGet(Router.StudentRoute.GetById)]
        public async Task<IActionResult> GetAsync(int id)
        {
            return NewResult(await _Mediator.Send(new GetQuery(id)));
        }
        [HttpPost(Router.StudentRoute.Create)]
        public async Task<IActionResult> AddAsync(AddStudentCommand request)
        {
            var response = await _Mediator.Send(request);
            return Ok(response);
        }
        [HttpPut(Router.StudentRoute.Update)]
        public async Task<IActionResult> UpdateAsync(EditStudentCommand request)
        {
            var response = await _Mediator.Send(request);


            return Ok(response);
        }
        [HttpDelete("")]
        public async Task<IActionResult> RemoveAsync(DeleteStudentCommand request)
        {
            var response = await _Mediator.Send(request);


            return Ok(response);
        }
        [HttpGet("Paginated")]
        public async Task<IActionResult> RemoveAsync([FromQuery] GetPaginatedListQuery query)
        {

            var q = await _Mediator.Send(query);

            var response = await _Mediator.Send(new GetPaginatedListQuery());


            return Ok(response);
        }
    }
}