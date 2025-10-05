using Microsoft.AspNetCore.Mvc;
using Prabodh_Satyal.Data;
using Prabodh_Satyal.Models;
using System.Diagnostics;

namespace Prabodh_Satyal.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepository<FacebookPost> _facebookRepository;
        private readonly IRepository<LinkedInPost> _linkedInRepository;

        public HomeController(IRepository<FacebookPost> facebookRepository, IRepository<LinkedInPost> linkedInRepository)
        {
            _facebookRepository = facebookRepository;
            _linkedInRepository = linkedInRepository;
        }

        // GET: /Home/Index
        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                FacebookPosts = _facebookRepository.GetAll()
                    .OrderByDescending(p => p.PostedOn)
                    .Take(3)
                    .ToList(),
                LinkedInPosts = _linkedInRepository.GetAll()
                    .OrderByDescending(p => p.PostedOn)
                    .Take(3)
                    .ToList()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Facebook()
        {
            return View();
        }
        public IActionResult LinkedIn()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
