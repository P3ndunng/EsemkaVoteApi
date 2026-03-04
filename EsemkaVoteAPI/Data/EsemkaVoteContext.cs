using EsemkaVote.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EsemkaVote.API.Data;

public class EsemkaVoteContext : DbContext
{
    public EsemkaVoteContext(DbContextOptions<EsemkaVoteContext> options) : base(options) { }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<VotingEvent> VotingEvents { get; set; }
    public DbSet<VotingCandidate> VotingCandidates { get; set; }
    public DbSet<Vote> Votes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(e => {
            e.HasKey(x => x.EmployeeId);
            e.Property(x => x.Email).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<VotingEvent>(e => {
            e.HasKey(x => x.VotingEventId);
            e.HasOne(x => x.Employee)
             .WithMany(x => x.VotingEvents)
             .HasForeignKey(x => x.EmployeeId);
        });

        modelBuilder.Entity<VotingCandidate>(e => {
            e.HasKey(x => x.VotingCandidateId);
            e.HasOne(x => x.VotingEvent)
             .WithMany(x => x.VotingCandidates)
             .HasForeignKey(x => x.VotingEventId);
        });

        modelBuilder.Entity<Vote>(e => {
            e.HasKey(x => x.VoteId);
            e.HasIndex(x => new { x.EmployeeId, x.VotingCandidateId }).IsUnique();
            e.HasOne(x => x.Employee)
             .WithMany(x => x.Votes)
             .HasForeignKey(x => x.EmployeeId);
            e.HasOne(x => x.VotingCandidate)
             .WithMany(x => x.Votes)
             .HasForeignKey(x => x.VotingCandidateId);
        });
    }
}
