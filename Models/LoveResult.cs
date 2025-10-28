using System.ComponentModel.DataAnnotations;

namespace LoveCalculator.Models
{
    public class LoveResult
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Me { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string BoyfriendOrGirlfriend { get; set; } = string.Empty;

        // Score between 0 and 100
        public int Score { get; set; }

        public string ResultText { get; set; } = string.Empty;

        public DateTime CalculatedAt { get; set; }
    }
}
