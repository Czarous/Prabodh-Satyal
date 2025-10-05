using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Prabodh_Satyal.Data
{
    public class FacebookPost
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Post URL is required.")]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        [StringLength(2000, ErrorMessage = "URL is too long.")]
        public string PostUrl { get; set; }

        public DateTime PostedOn { get; set; } = DateTime.UtcNow;
    }

    public class LinkedInPost
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Post URL is required.")]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        [StringLength(2000, ErrorMessage = "URL is too long.")]
        public string PostUrl { get; set; }

        public DateTime PostedOn { get; set; } = DateTime.UtcNow;
    }

    public class AdminUser
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Username { get; set; }

        public string IdentityUserId { get; set; }

        public IdentityUser IdentityUser { get; set; }
    }

    public class DashboardViewModel
    {
        public List<FacebookPost> FacebookPosts { get; set; }
        public List<LinkedInPost> LinkedInPosts { get; set; }
        public List<AdminUser> AdminUsers { get; set; }
    }
}