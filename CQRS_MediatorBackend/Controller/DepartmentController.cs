using Application.Department.Commands.Create;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private IMediator _mediator;
        public DepartmentController( IMediator mediator )
        {
            _mediator = mediator;

        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateDeptCommand command)
        {
            var deptId = await _mediator.Send(command);
            return Ok(deptId);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var depts = await _mediator.Send(new Application.Department.Queries.List.GetDaptsQuery());
            return Ok(depts);
        }

    




    }
}
