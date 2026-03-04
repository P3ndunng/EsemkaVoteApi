namespace EsemkaVote.API.DTOs;

// ===== AUTH =====
public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public int EmployeeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

// ===== VOTING EVENTS =====
public class VotingEventResponse
{
    public int VotingEventId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalVoters { get; set; }
    public bool AlreadyVoted { get; set; }
    public int? VotedCandidateId { get; set; }
}

// ===== CANDIDATES =====
public class CandidateResponse
{
    public int VotingCandidateId { get; set; }
    public int VotingEventId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Division { get; set; }
    public string? Photo { get; set; }
    public int VoteCount { get; set; }
}

// ===== VOTE =====
public class VoteRequest
{
    public int VotingCandidateId { get; set; }
}

public class VoteResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
