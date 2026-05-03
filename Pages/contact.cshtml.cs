using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using GreenswampSite.Services; 

namespace GreenswampSite.Pages
{
    public class ContactModel : PageModel
    {
        private readonly ILogger<ContactModel> _logger;
        private readonly ICsvService _csvService; 

        [BindProperty]
        public ContactInput Contact { get; set; }

        public ContactModel(ILogger<ContactModel> logger, ICsvService csvService)
        {
            _logger = logger;
            _csvService = csvService; 
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            if (!string.IsNullOrEmpty(Contact.Email) &&
                !Contact.Email.EndsWith(".edu", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("Contact.Email", "Only .edu email addresses are allowed");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _csvService.SaveContactAsync(Contact);

            _logger.LogInformation($"Contact from: {Contact.Name} ({Contact.Email}), Topic: {Contact.Topic}, Message: {Contact.Message}");

            TempData["SuccessMessage"] = "Your message has been sent successfully!";
            return RedirectToPage();
        }
    }

    public class ContactInput
    {
        [Required(ErrorMessage = "Name is required")]
        [Display(Name = "Your Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Display(Name = "Your Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Topic is required")]
        [Display(Name = "Message Topic")]
        public string Topic { get; set; }

        [Required(ErrorMessage = "Message is required")]
        [MinLength(10, ErrorMessage = "Message must be at least 10 characters")]
        [Display(Name = "Your Message")]
        public string Message { get; set; }
    }
}