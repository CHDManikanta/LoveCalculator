using System.ComponentModel.DataAnnotations;

namespace LoveCalculator.Models
{
    public class LoveFormModel
    {
        [Required]
        [MaxLength(50)]
        [Display(Name = "Your Name")]
        public string? NameA { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Partner's Name")]
        public string? NameB { get; set; }

        [Required]
        [MaxLength(20)]
        [Display(Name = "Are you the boyfriend or girlfriend?")]
        public string? BoyfriendOrGirlfriend { get; set; }
    }
}