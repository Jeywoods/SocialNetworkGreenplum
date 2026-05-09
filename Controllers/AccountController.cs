using GreenswampSite.Data;
using GreenswampSite.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenswampSite.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<Auth> _userManager;
    private readonly SignInManager<Auth> _signInManager;
    private readonly AppDbContext _context;

    public AccountController(
        UserManager<Auth> userManager,
        SignInManager<Auth> signInManager,
        AppDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password, bool rememberMe, string? returnUrl = null)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ModelState.AddModelError("", "Email and password are required");
            return View();
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            ModelState.AddModelError("", "Invalid email or password");
            return View();
        }

        var result = await _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            return RedirectToLocal(returnUrl);
        }

        ModelState.AddModelError("", "Invalid login attempt");
        return View();
    }

    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(string username, string email, string password, string? returnUrl = null)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ModelState.AddModelError("", "All fields are required");
            return View();
        }

        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser != null)
        {
            ModelState.AddModelError("", "Email already registered");
            return View();
        }

        var existingUsername = await _context.Users.FirstOrDefaultAsync(u => u.username == username);
        if (existingUsername != null)
        {
            ModelState.AddModelError("", "Username already taken");
            return View();
        }

        var auth = new Auth
        {
            UserName = username,
            Email = email,
            DisplayName = username
        };

        var result = await _userManager.CreateAsync(auth, password);
        if (result.Succeeded)
        {
            // Создаём пользователя с AuthId (без FOREIGN KEY)
            var user = new User
            {
                username = username,
                display_name = username,
                created_at = DateTime.Now,
                is_active = true,
                AuthId = auth.Id
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _signInManager.SignInAsync(auth, isPersistent: false);
            return RedirectToLocal(returnUrl);
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError("", error.Description);
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Logout(string? returnUrl = null)
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Feed");
    }
}