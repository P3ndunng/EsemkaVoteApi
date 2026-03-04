namespace EsemkaVote.API.Models;

public class Employee
{
    public int EmployeeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Division { get; set; }

    public ICollection<VotingEvent> VotingEvents { get; set; } = new List<VotingEvent>();
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
}

public class VotingEvent
{
    public int VotingEventId { get; set; }
    public int EmployeeId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalVoters { get; set; }

    public Employee Employee { get; set; } = null!;
    public ICollection<VotingCandidate> VotingCandidates { get; set; } = new List<VotingCandidate>();
}

public class VotingCandidate
{
    public int VotingCandidateId { get; set; }
    public int VotingEventId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Division { get; set; }
    public string? Photo { get; set; }

    public VotingEvent VotingEvent { get; set; } = null!;
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
}

public class Vote
{
    public int VoteId { get; set; }
    public int EmployeeId { get; set; }
    public int VotingCandidateId { get; set; }
    public DateTime VotedAt { get; set; }

    public Employee Employee { get; set; } = null!;
    public VotingCandidate VotingCandidate { get; set; } = null!;
}
