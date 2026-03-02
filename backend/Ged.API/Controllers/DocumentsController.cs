using Ged.Application.Commands;
using Ged.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ged.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DocumentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var document = await _mediator.Send(new GetDocumentByIdQuery(id));
        return document == null ? NotFound() : Ok(document);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var documents = await _mediator.Send(new GetAllDocumentsQuery());
        return Ok(documents);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDocumentCommand command)
    {
        var document = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = document.Id }, document);
    }
}
