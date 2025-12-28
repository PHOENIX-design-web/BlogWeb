using BlogWeb.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogWeb.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<IdentityUser> _usermaneger;
        private readonly RoleManager<IdentityRole> _rolemaneger;
        private readonly SignInManager<IdentityUser> _signinmaneger;

        public AuthController(UserManager<IdentityUser> userManager,RoleManager<IdentityRole>roleManager,SignInManager<IdentityUser>signInManager)
        {
            _usermaneger = userManager;
            _rolemaneger=roleManager;
            _signinmaneger=signInManager;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user=new IdentityUser { UserName = model.Email,Email = model.Email};
               var result= await _usermaneger.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                   if(!await _rolemaneger.RoleExistsAsync("User"))
                    {

                        await _rolemaneger.CreateAsync(new IdentityRole("User"));
                    }
                    if (model.IsAuthor)
                    {
                        if (!await _rolemaneger.RoleExistsAsync("Author"))
                        {
                            await _rolemaneger.CreateAsync(new IdentityRole("Author"));
                        }
                        await _usermaneger.AddToRoleAsync(user, "Author");
                    }

                    await _usermaneger.AddToRoleAsync(user ,"User");
                    await _signinmaneger.SignInAsync(user, true);
                    return RedirectToAction("Index","Post");
                }
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user=await _usermaneger.FindByEmailAsync(model.Email);
                if(user==null)
                {
                    ModelState.AddModelError("", "Email Or password Is Incorrect");
                    return View(model);
                }
           var signinresult=    await _signinmaneger.PasswordSignInAsync(user, model.Password,false,false);
                if (!signinresult.Succeeded) {
                    ModelState.AddModelError("", "Email Or password Is Incorrect");
                    return View(model);
                }
                return RedirectToAction("Index", "Post");
            }
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
           await _signinmaneger.SignOutAsync();
            return RedirectToAction("Index", "Post");
        }
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
