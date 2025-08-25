using System.Diagnostics;
using FizzBuzzApp.Interfaces;
using FizzBuzzApp.Models;
using FizzBuzzApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace FizzBuzzApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IFizzBuzzService _fizzBuzzService;

        public HomeController(IFizzBuzzService fizzBuzzService)
        {
            _fizzBuzzService = fizzBuzzService;
        }

        public IActionResult Index()
        {
            var fizzBuzzService = new FizzBuzzService();
            var homePageViewModel = new Models.ViewModels.HomePageViewModel();

            homePageViewModel.Result = fizzBuzzService.GetResult();

            return View(homePageViewModel);
        }
    }
}
