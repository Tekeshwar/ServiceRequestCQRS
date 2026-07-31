using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceRequestCQRS.Commands.AssignTechnician;
using ServiceRequestCQRS.Commands.CancelServiceRequest;
using ServiceRequestCQRS.Commands.CloseServiceRequest;
using ServiceRequestCQRS.Commands.CreateServiceRequest;

namespace ServiceRequestCQRS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceRequestController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create(
        CreateServiceRequestCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        [HttpPut("{id}/assign")]
        public async Task<IActionResult> AssignTechnician(Guid id, AssignTechnicianCommand command)
        {
            command.ServiceRequestId = id;
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();
            return Ok("Technician assigned successfully.");
        }

        [HttpPut("{id}/close")]
        public async Task<IActionResult> Close(Guid id)
        {
            var result = await _mediator.Send(new CloseServiceRequestCommand
            {
                ServiceRequestId = id
            });

            if (!result)
                return NotFound();

            return Ok("Request Closed");
        }

        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> Cancel(Guid id, CancelServiceRequestCommand command)
        {
            command.ServiceRequestId = id;
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return Ok("Request Cancelled");
        }
    }
}
