using EsemkaVote.API.Data;
using EsemkaVote.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EsemkaVote.API.Controllers;

[ApiController]
[Route("api/voting-events")]
public class VotingEventsController : ControllerBase
{
    private readonly EsemkaVoteContext _context;

    public VotingEventsController(EsemkaVoteContext context)
    {
        _context = context;
    }

    /// <summary>Get semua voting events untuk employee</summary>
    [HttpGet]
    public async Task<IActionResult> GetVotingEvents([FromQuery] int empID)
    {
        var events = await _context.VotingEvents.ToListAsync();

        var result = events.Select(e =>
        {
            // Cek apakah employee sudah vote di event ini
            var votedCandidate = _context.Votes
                .Include(v => v.VotingCandidate)
                .FirstOrDefault(v => v.EmployeeId == empID
                    && v.VotingCandidate.VotingEventId == e.VotingEventId);

            return new VotingEventResponse
            {
                VotingEventId = e.VotingEventId,
                Title = e.Title,
                Description = e.Description,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                TotalVoters = e.TotalVoters,
                AlreadyVoted = votedCandidate != null,
                VotedCandidateId = votedCandidate?.VotingCandidateId
            };
        }).ToList();

        return Ok(result);
    }
}
