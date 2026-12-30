using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LogicC_.Data;
using LogicC_.Models;

namespace LogicC_.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _db;

        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Phone { get; set; }

        public RegisterModel(AppDbContext db)
        {
            _db = db;
        }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = new User
            {
                Name = Name,
                Email = Email,
                Phone = Phone
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            return RedirectToPage("/Index");
        }
    }
}