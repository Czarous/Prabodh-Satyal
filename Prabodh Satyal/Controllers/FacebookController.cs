using Microsoft.AspNetCore.Mvc;
using Prabodh_Satyal.Data;
using System.Linq;

namespace Prabodh_Satyal.Controllers
{
    public class FacebookController : Controller
    {
        private readonly IRepository<FacebookPost> _facebookRepository;

        public FacebookController(IRepository<FacebookPost> facebookRepository)
        {
            _facebookRepository = facebookRepository;
        }

        // GET: /Facebook/Index
        public IActionResult Index(int page = 1, int pageSize = 9)
        {
            var posts = _facebookRepository.GetAll()
                .OrderByDescending(p => p.PostedOn)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return View(posts);
        }

        // GET: /Facebook/Facebook1 (AJAX)
        public IActionResult _FacebookPosts(int page = 1, int pageSize = 9)
        {

            Console.WriteLine($"_FacebookPosts called: page={page}, pageSize={pageSize}");
            try
            {
                var posts = _facebookRepository.GetAll()
                    .OrderByDescending(p => p.PostedOn)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                Console.WriteLine($"Posts retrieved: {posts.Count}");
                return PartialView("_FacebookPosts", posts);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in _FacebookPosts: {ex.Message}");
                throw;
            }
        }
    }
}