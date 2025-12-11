using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolProject.Core.Features.Departments.Queries.Models;

namespace SchoolProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] int id)
        {
            var dept = await _mediator.Send(new GetDepartmnetByIdQuery(id));


            return Ok(dept);
        }
    }
}
