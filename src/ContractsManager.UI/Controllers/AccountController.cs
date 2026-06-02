using ContractsManager.Core.Domain.IdentityEntities;
using ContractsManager.Core.DTO;
using ContractsManager.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ContractsManager.UI.Controllers;

[Route("[controller]/[action]")]
[AllowAnonymous]
public class AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<ApplicationRole> roleManager) : Controller
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDTO registerDTO)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Errors = ModelState.Values
            .SelectMany(temp => temp.Errors)
            .Select(temp => temp.ErrorMessage);

            return View(registerDTO);
        }

        ApplicationUser user = new()
        {
            Email = registerDTO.Email,
            PhoneNumber = registerDTO.Phone,
            UserName = registerDTO.Email,
            PersonName = registerDTO.PersonName
        };

        IdentityResult result = await _userManager.CreateAsync(user, registerDTO.Password);

        if (!result.Succeeded)
        {

            foreach (IdentityError error in result.Errors)
            {
                ModelState.AddModelError("Register", error.Description);
            }

            ViewBag.Errors = ModelState.Values
                .SelectMany(temp => temp.Errors)
                .Select(temp => temp.ErrorMessage);

            return View(registerDTO);
        }

        string roleName = registerDTO.UserType.ToString();

        if (await _roleManager.FindByNameAsync(roleName) is null)
        {
            ApplicationRole role = new() { Name = roleName };
            await _roleManager.CreateAsync(role);
        }

        await _userManager.AddToRoleAsync(user, roleName);
        await _signInManager.SignInAsync(user, isPersistent: false);

        return RedirectToAction(nameof(PersonController.Index), "Person");
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDTO loginDTO)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Errors = ModelState.Values
            .SelectMany(temp => temp.Errors)
            .Select(temp => temp.ErrorMessage);

            return View(loginDTO);
        }

        var result = await _signInManager.PasswordSignInAsync(loginDTO.Email, loginDTO.Password, isPersistent: false, lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            ModelState.AddModelError("Login", "Invalid email or password");

            return View(loginDTO);
        }

        ApplicationUser? user = await _userManager.FindByEmailAsync(loginDTO.Email);

        if (user != null)
        {
            if (await _userManager.IsInRoleAsync(user, UserTypeOptions.Admin.ToString()))
            {
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }
        }

        return RedirectToAction(nameof(PersonController.Index), "Person", new { area = "" });
    }

    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return RedirectToAction(nameof(PersonController.Index), "Person");
    }

    public async Task<IActionResult> IsEmailAlreadyRegistered(string email)
    {
        ApplicationUser? user = await _userManager.FindByEmailAsync(email);

        if (user != null)
        {
            return Json(false); // invalid
        }
        else
        {
            return Json(true); // valid
        }
    }
}