using System.ComponentModel.DataAnnotations;

namespace SchoolWebAppClient.Models
{
    public class SchoolClient
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string Sections { get; set; } = string.Empty;

        [StringLength(100)]
        public string Director { get; set; } = string.Empty;

        public double Rating { get; set; }

        public string? WebSite { get; set; }
    }
}