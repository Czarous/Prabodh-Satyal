using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;

namespace Prabodh_Satyal.Controllers
{


    public class EmailController : Controller
    {
        [HttpPost]
        [Route("submit")]
        public IActionResult SendEmail(string fullName, string address, string email, string profession, string organization, string meetingMethod, string outcome, string rulesAgreement, string disclaimer, string suggestions, string signature)
        {
            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("your-email@gmail.com", "your-app-password"),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("your-email@gmail.com"),
                    Subject = "Class Registration Form Submission",
                    Body = $@"
                    Full Name: {fullName}
                    Mailing Address: {address}
                    Email Address: {email}
                    Profession: {profession}
                    Organization: {organization}
                    Preferred Meeting Method: {meetingMethod}
                    Expected Outcome: {outcome}
                    Rules Agreement: {rulesAgreement}
                    Disclaimer Agreement: {disclaimer}
                    Suggestions: {suggestions}
                    Signature: {signature}
                ",
                    IsBodyHtml = false
                };

                mailMessage.To.Add("recipient-email@example.com"); // Replace with recipient's email

                smtpClient.Send(mailMessage);
                return Ok("Email sent successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error sending email: {ex.Message}");
            }
        }
    }
}