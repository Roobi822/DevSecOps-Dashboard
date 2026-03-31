using System.ComponentModel.DataAnnotations;

namespace DevSecOpsDashboard.API.Models
{
    public class EnvironmentHealth
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string EnvironmentName { get; set; } = string.Empty;

        public bool IsHealthy { get; set; } = true;

        public DateTime LastCheckedAt { get; set; } = DateTime.UtcNow;

        public double UptimePercentage { get; set; } = 100;

        public int ResponseTimeMs { get; set; } = 0;

        public string? StatusMessage { get; set; }
    }
}