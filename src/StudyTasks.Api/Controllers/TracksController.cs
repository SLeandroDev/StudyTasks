using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyTasks.Application.Tracks;

namespace StudyTasks.Api.Controllers;

[ApiController]
[Authorize]
[Route("tracks")]
public sealed class TracksController : ControllerBase
{
    private readonly IStudyTrackService _trackService;

    public TracksController(IStudyTrackService trackService)
    {
        _trackService = trackService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TrackResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TrackResponse>>> List(CancellationToken cancellationToken)
    {
        var items = await _trackService.ListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TrackResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<TrackResponse>> Create([FromBody] CreateTrackRequest request, CancellationToken cancellationToken)
    {
        var created = await _trackService.CreateAsync(request, cancellationToken);
        return Ok(created);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TrackResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<TrackResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var track = await _trackService.GetByIdAsync(id, cancellationToken);
        return Ok(track);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TrackResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<TrackResponse>> Update(Guid id, [FromBody] UpdateTrackRequest request, CancellationToken cancellationToken)
    {
        var updated = await _trackService.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }
}
