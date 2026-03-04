using EsemkaVote.API.Data;
using EsemkaVote.API.DTOs;
using EsemkaVote.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EsemkaVote.API.Controllers;

[ApiController]
[Route("api/vote")]
[Authorize]
public class VoteController : ControllerBase
{
    private readonly EsemkaVoteContext _context;

    public VoteController(EsemkaVoteContext context)
    {
        _context = context;
    }

    /// <summary>Kirim suara untuk kandidat</summary>
    [HttpPost("{votingEventID}")]
    public async Task<IActionResult> CastVote(int votingEventID, [FromBody] VoteRequest request)
    {
        // Ambil empID dari JWT token
        var empIdClaim = User.Claims.FirstOrDefault(c => c.Type == "empID");
        if (empIdClaim == null)
            return Unauthorized("Token tidak valid");

        int employeeId = int.Parse(empIdClaim.Value);

        // Cek kandidat ada dan masuk event yang benar
        var candidate = await _context.VotingCandidates
            .FirstOrDefaultAsync(c => c.VotingCandidateId == request.VotingCandidateId
                                   && c.VotingEventId == votingEventID);
        if (candidate == null)
            return NotFound("Kandidat tidak ditemukan");

        // Cek apakah sudah pernah vote di event ini
        var alreadyVoted = await _context.Votes
            .Include(v => v.VotingCandidate)
            .AnyAsync(v => v.EmployeeId == employeeId
                        && v.VotingCandidate.VotingEventId == votingEventID);

        if (alreadyVoted)
            return BadRequest(new VoteResponse { Success = false, Message = "Anda sudah melakukan voting" });

        // Simpan vote
        var vote = new Vote
        {
            EmployeeId = employeeId,
            VotingCandidateId = request.VotingCandidateId,
            VotedAt = DateTime.Now
        };
        _context.Votes.Add(vote);

        // Update total voters di event
        var votingEvent = await _context.VotingEvents.FindAsync(votingEventID);
        if (votingEvent != null)
            votingEvent.TotalVoters += 1;

        await _context.SaveChangesAsync();

        return Ok(new VoteResponse { Success = true, Message = "Voting berhasil" });
    }
}
