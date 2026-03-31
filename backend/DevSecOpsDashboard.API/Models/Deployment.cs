using System.ComponentModel.DataAnnotations;

namespace DevSecOpsDashboard.API.Models
{
    public class Deployment
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string ApplicationName { get; set; } = string.Empty;

        [Required]
        public string Environment { get; set; } = string.Empty; // Dev, Staging, Production

        [Required]
        public string Status { get; set; } = "Pending"; // Success, Failed, Pending, In Progress

        [StringLength(50)]
        public string? Version { get; set; }

        public int? DeployedById { get; set; }
        public User? DeployedBy { get; set; }

        public DateTime DeployedAt { get; set; } = DateTime.UtcNow;

        public DateTime? StartedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public string? LogUrl { get; set; }

        public string? PipelineUrl { get; set; }

        [StringLength(1000)]
        public string? ErrorMessage { get; set; }

        public string? CommitHash { get; set; }

        [StringLength(255)]
        public string? Branch { get; set; }
    }
}