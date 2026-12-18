using Data_Hospital_Manager.Entities;
using Hospital_Manager.ViewModels.User;
using Data_Hospital_Manager.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Core_Hospital_Manager.Interfaces;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Hospital_Manager.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<User> sim;
        private readonly UserManager<User> um;
        private readonly IHospitalService h_service;
        private readonly IDoctorService d_service;
        private readonly IPatientService p_service;
        public AccountController(SignInManager<User> sim, UserManager<User> um)
        {
            this.sim = sim;
            this.um = um;
        }
        private async Task PopulateRegisterDropdowns()
        {
            ViewBag.Hospitals = new SelectList(await h_service.GetAllAsync(), "Id", "Name");
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel lvm)
        {
            if (!ModelState.IsValid)
            {
                return View(lvm);
            }
            var result = await sim.PasswordSignInAsync(lvm.UserName, lvm.Password, lvm.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Hospital");
            }
            ModelState.AddModelError(string.Empty, "Wrong username or password.");
            return View(lvm);
        }
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            await PopulateRegisterDropdowns();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel rvm)
        {
            if (um.NormalizeName(rvm.UserName) == um.NormalizeName(IdentitySeeder.AdminUserName))
            {
                ModelState.AddModelError(nameof(rvm.UserName), "This username is reserved.");
            }

            if (!ModelState.IsValid)
            {
                return View(rvm);
            }
            var user = new User
            {
                FirstName = rvm.FirstName,
                LastName = rvm.LastName,
                UserName = rvm.UserName,
                Email = rvm.Email
            };
            var result = await um.CreateAsync(user, rvm.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Hospital");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(rvm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await sim.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
