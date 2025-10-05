using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Prabodh_Satyal.Data;
using Prabodh_Satyal.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Prabodh_Satyal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IRepository<FacebookPost> _facebookRepository;
        private readonly IRepository<LinkedInPost> _linkedinRepository;
        private readonly IRepository<AdminUser> _adminUserRepository;

        public AdminController(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            IRepository<FacebookPost> facebookRepository,
            IRepository<LinkedInPost> linkedinRepository,
            IRepository<AdminUser> adminUserRepository)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _facebookRepository = facebookRepository;
            _linkedinRepository = linkedinRepository;
            _adminUserRepository = adminUserRepository;
        }

        // Login Actions
        [AllowAnonymous]
        public IActionResult Login() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.Username);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, model.RememberMe, false);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Login failed. Please try again.");
                return View(model);
            }

            return RedirectToAction("Dashboard");
        }

        // Logout Action
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // Dashboard Action
        public IActionResult Dashboard(int facebookPage = 1, int linkedinPage = 1, int adminPage = 1, int pageSize = 10)
        {
            var facebookCount = _facebookRepository.GetAll().Count();
            var linkedinCount = _linkedinRepository.GetAll().Count();
            var adminCount = _adminUserRepository.GetAll().Count();

            var viewModel = new DashboardViewModel
            {
                FacebookPosts = _facebookRepository.GetAll()
                    .OrderByDescending(p => p.PostedOn)
                    .Skip((facebookPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList(),
                LinkedInPosts = _linkedinRepository.GetAll()
                    .OrderByDescending(p => p.PostedOn)
                    .Skip((linkedinPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList(),
                AdminUsers = _adminUserRepository.GetAll()
                    .OrderBy(a => a.Username)
                    .Skip((adminPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList()
            };

            ViewBag.FacebookPage = facebookPage;
            ViewBag.LinkedInPage = linkedinPage;
            ViewBag.AdminPage = adminPage;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalFacebookPages = (int)Math.Ceiling(facebookCount / (double)pageSize);
            ViewBag.TotalLinkedInPages = (int)Math.Ceiling(linkedinCount / (double)pageSize);
            ViewBag.TotalAdminPages = (int)Math.Ceiling(adminCount / (double)pageSize);

            return View(viewModel);
        }

        // Facebook CRUD Operations
        public IActionResult CreateFacebook() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFacebook(FacebookPost post)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _facebookRepository.AddAsync(post);
                    await _facebookRepository.SaveChangesAsync();
                    TempData["Success"] = "Facebook post created successfully.";
                    return RedirectToAction("Dashboard");
                }
                catch (Exception)
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while saving the post. Please try again.");
                }
            }
            return View(post);
        }

        public async Task<IActionResult> EditFacebook(int id)
        {
            var post = await _facebookRepository.FindAsync(id);
            if (post == null) return NotFound();
            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFacebook(FacebookPost post)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _facebookRepository.UpdateAsync(post);
                    await _facebookRepository.SaveChangesAsync();
                    TempData["Success"] = "Facebook post updated successfully.";
                    return RedirectToAction("Dashboard");
                }
                catch (Exception)
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while updating the post. Please try again.");
                }
            }
            return View(post);
        }

        public async Task<IActionResult> DeleteFacebook(int id)
        {
            var post = await _facebookRepository.FindAsync(id);
            if (post == null) return NotFound();
            return View(post);
        }

        [HttpPost, ActionName("DeleteFacebook")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFacebookConfirmed(int id)
        {
            var post = await _facebookRepository.FindAsync(id);
            if (post != null)
            {
                try
                {
                    await _facebookRepository.DeleteAsync(post);
                    await _facebookRepository.SaveChangesAsync();
                    TempData["Success"] = "Facebook post deleted successfully.";
                }
                catch (Exception)
                {
                    TempData["Error"] = "An error occurred while deleting the post. Please try again.";
                }
            }
            return RedirectToAction("Dashboard");
        }

        // LinkedIn CRUD Operations
        public IActionResult CreateLinkedIn() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateLinkedIn(LinkedInPost post)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _linkedinRepository.AddAsync(post);
                    await _linkedinRepository.SaveChangesAsync();
                    TempData["Success"] = "LinkedIn post created successfully.";
                    return RedirectToAction("Dashboard");
                }
                catch (Exception)
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while saving the post. Please try again.");
                }
            }
            return View(post);
        }

        public async Task<IActionResult> EditLinkedIn(int id)
        {
            var post = await _linkedinRepository.FindAsync(id);
            if (post == null) return NotFound();
            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditLinkedIn(LinkedInPost post)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _linkedinRepository.UpdateAsync(post);
                    await _linkedinRepository.SaveChangesAsync();
                    TempData["Success"] = "LinkedIn post updated successfully.";
                }
                catch (Exception)
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while updating the post. Please try again.");
                }
            }
            return View(post);
        }

        public async Task<IActionResult> DeleteLinkedIn(int id)
        {
            var post = await _linkedinRepository.FindAsync(id);
            if (post == null) return NotFound();
            return View(post);
        }

        [HttpPost, ActionName("DeleteLinkedIn")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteLinkedInConfirmed(int id)
        {
            var post = await _linkedinRepository.FindAsync(id);
            if (post != null)
            {
                try
                {
                    await _linkedinRepository.DeleteAsync(post);
                    await _linkedinRepository.SaveChangesAsync();
                    TempData["Success"] = "LinkedIn post deleted successfully.";
                }
                catch (Exception)
                {
                    TempData["Error"] = "An error occurred while deleting the post. Please try again.";
                }
            }
            return RedirectToAction("Dashboard");
        }
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }

    
}