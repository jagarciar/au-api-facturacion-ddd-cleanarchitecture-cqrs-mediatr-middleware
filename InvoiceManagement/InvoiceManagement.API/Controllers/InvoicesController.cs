using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InvoicesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInvoiceById(Guid id)
        {
            var query = new Application.Queries.GetInvoiceByIdQuery(id);
            var invoice = await _mediator.Send(query);
            if (invoice == null)
            {
                return NotFound();
            }
            return Ok(invoice);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInvoices()
        {
            var query = new Application.Queries.GetAllInvoicesQuery();
            var invoices = await _mediator.Send(query);
            return Ok(invoices);
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice([FromBody] Application.Commands.CreateInvoiceCommand command)
        {
            var invoice = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetInvoiceById), new { id = invoice.Id }, invoice);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInvoice(Guid id, [FromBody] Application.Commands.UpdateInvoiceCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest("Invoice ID mismatch.");
            }
            var invoice = await _mediator.Send(command);
            return Ok(invoice);
        }

        [HttpPut("{id}/pay")]
        public async Task<IActionResult> PayInvoice(Guid id)
        {
            var command = new Application.Commands.PayInvoiceCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelInvoice(Guid id)
        {
            var command = new Application.Commands.CancelInvoiceCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoice(Guid id)
        {
            var command = new Application.Commands.DeleteInvoiceCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpPut("{id}/issue")]
        public async Task<IActionResult> IssueInvoice(Guid id)
        {
            var command = new Application.Commands.IssueInvoiceCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetInvoiceByIdAndCustomerId( Guid customerId)
        {
            var query = new Application.Queries.GetInvoicesByCustomerQuery(customerId);
            var invoice = await _mediator.Send(query);
            if (invoice == null)
            {
                return NotFound();
            }
            return Ok(invoice);
        }

        [HttpGet("status/{status}")]
        public async Task<IActionResult> GetInvoicesByStatus(InvoiceManagement.Domain.Enums.InvoiceStatus status)
        {
            var query = new Application.Queries.GetInvoicesByStatusQuery(status);
            var invoices = await _mediator.Send(query);
            return Ok(invoices);
        }

        [HttpPost("{id}/lines")]
        public async Task<IActionResult> AddInvoiceLine(Guid id, [FromBody] Application.Commands.AddInvoiceLineCommand command)
        {
            if (id != command.InvoiceId)
            {
                return BadRequest("Invoice ID mismatch.");
            }
            var invoice = await _mediator.Send(command);
            return Ok(invoice);
        }

        [HttpDelete("{id}/lines/{lineId}")]
        public async Task<IActionResult> RemoveInvoiceLine(
    Guid id,
    Guid lineId)
        {
            var command = new Application.Commands.RemoveInvoiceLineCommand(
                id,
                lineId);

            await _mediator.Send(command);

            return NoContent();
        }
    }
}
