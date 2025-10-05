using Microsoft.AspNetCore.Mvc;
using Prabodh_Satyal.Data;
using System.Linq;


namespace Prabodh_Satyal.Controllers
{
    public class LinkedInController : Controller
    
        
        {
            private readonly IRepository<LinkedInPost> _linkedRepository;

            public LinkedInController(IRepository<LinkedInPost> linkedRepository)
            {
            _linkedRepository = linkedRepository;
            }

            // GET: /Facebook/Index
            public IActionResult Index(int page = 1, int pageSize = 10)
            {
                var posts = _linkedRepository.GetAll()
                    .OrderByDescending(p => p.PostedOn)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return View(posts);
            }

            // GET: /Facebook/Index1 (AJAX)
            public IActionResult _LinkedInPosts(int page = 1, int pageSize = 10)
            {
                var posts = _linkedRepository.GetAll()
                    .OrderByDescending(p => p.PostedOn)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return PartialView("_LinkedInPosts", posts);
            }
        }
    }