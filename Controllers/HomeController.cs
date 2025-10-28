using LoveCalculator.Services;
using LoveCalculator.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LoveCalculator.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILoveCalculatorService _service;

        public HomeController(ILoveCalculatorService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Calculate(LoveFormModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var result = await _service.CalculateAsync(model.NameA!, model.NameB!);

            return View("Result", result);
        }
    }

    public class LoveFormModel
    {
        [Required]
        [MaxLength(50)]
        [Display(Name = "Name A")]
        public string? NameA { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Name B")]
        public string? NameB { get; set; }

        [Required]
        [MaxLength(20)]
        [Display(Name = "Are you the boyfriend or girlfriend?")]
        public string? BoyfriendOrGirlfriend { get; set; }
    }
}
