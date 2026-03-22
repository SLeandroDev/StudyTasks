using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyTasks.Application.Cards;
using StudyTasks.Domain.Enums;

namespace StudyTasks.Api.Controllers;

[ApiController]
[Authorize]
[Route("cards")]
public sealed class CardsController : ControllerBase
{
    private readonly IStudyCardService _cardService;

    public CardsController(IStudyCardService cardService)
    {
        _cardService = cardService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CardResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CardResponse>>> List(
        [FromQuery] Guid? studyTrackId,
        [FromQuery] CardStatus? status,
        [FromQuery] Guid? categoryId,
        CancellationToken cancellationToken)
    {
        var items = await _cardService.ListAsync(studyTrackId, status, categoryId, cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CardResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CardResponse>> Create([FromBody] CreateCardRequest request, CancellationToken cancellationToken)
    {
        var created = await _cardService.CreateAsync(request, cancellationToken);
        return Ok(created);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CardResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CardResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var card = await _cardService.GetByIdAsync(id, cancellationToken);
        return Ok(card);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(CardResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CardResponse>> Update(Guid id, [FromBody] UpdateCardRequest request, CancellationToken cancellationToken)
    {
        var updated = await _cardService.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(CardResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CardResponse>> PatchStatus(Guid id, [FromBody] PatchCardStatusRequest request, CancellationToken cancellationToken)
    {
        var updated = await _cardService.PatchStatusAsync(id, request, cancellationToken);
        return Ok(updated);
    }
}
