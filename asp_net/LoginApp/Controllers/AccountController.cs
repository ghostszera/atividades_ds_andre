using Microsoft.AspNetCore.Mvc;
using LoginApp.Models;

namespace LoginApp.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid && model.Username == "admin" && model.Password == "123")
                return RedirectToAction("Success");
            return View(model);
        }

        public IActionResult Success() => Content("Login realizado com sucesso!");
    }
}