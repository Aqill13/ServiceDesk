using Application.Features.Departments.Commands.Create;
using Application.Features.Departments.Commands.Deactivate;
using Application.Features.Departments.Commands.Update;
using Application.Features.Departments.DTOs;
using Application.Features.Departments.Queries.GetAll;
using Application.Features.Departments.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Contracts.Departments;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly ISender _sender;
        public DepartmentsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDepartmentCommand command, CancellationToken cancellationToken)
        {
            var id = await _sender.Send(command, cancellationToken);
            return Created($"/api/departments/{id}", new { id });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<DepartmentResponse>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetByIdQuery(id), cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<DepartmentResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _sender.Send(new GetAllQuery(), cancellationToken);
            return Ok(result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateDepartmentRequest request, 
            CancellationToken cancellationToken)
        {
            var updateCommand = new UpdateDepartmentCommand(
                id,
                request.Name,
                request.Description
            );
            await _sender.Send(updateCommand, cancellationToken);
            return NoContent();
        }
        [HttpPost("{id:guid}/deactivate")]
        public async Task<IActionResult> Deactivate([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var deactivateCommand = new DeactivateDepartmentCommand(id);
            await _sender.Send(deactivateCommand, cancellationToken);
            return NoContent();
        }
    }
}
