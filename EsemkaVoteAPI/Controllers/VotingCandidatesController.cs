using EsemkaVote.API.Data;
using EsemkaVote.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EsemkaVote.API.Controllers;

[ApiController]
[Route("api/voting-candidates")]
public class VotingCandidatesController : ControllerBase
{
    private readonly EsemkaVoteContext _context;

    public VotingCandidatesController(EsemkaVoteContext context)
    {
        _context = context;
    }

    /// <summary>Get semua kandidat berdasarkan voting event</summary>
    [HttpGet("{votingEventID}")]
    [Authorize]
    public async Task<IActionResult> GetCandidates(int votingEventID)
    {
        var eventExists = await _context.VotingEvents.AnyAsync(e => e.VotingEventId == votingEventID);
        if (!eventExists)
            return NotFound("Data not found");

        var candidates = await _context.VotingCandidates
            .Where(c => c.VotingEventId == votingEventID)
            .Select(c => new CandidateResponse
            {
                VotingCandidateId = c.VotingCandidateId,
                VotingEventId = c.VotingEventId,
                Name = c.Name,
                Division = c.Division,
                Photo = c.Photo,
                VoteCount = c.Votes.Count
            })
            .ToListAsync();

        return Ok(candidates);
    }
}
