using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private IMediator _mediator;
        public EmployeeController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] Application.Employee.Commands.Create.CreateEmpCommand command)
        {
            var empId = await _mediator.Send(command);
            return Ok(empId);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var emps = await _mediator.Send(new Application.Employee.Queries.list.GetEmpListQuery());
            return Ok(emps);
        }


    }
}
