using CoreApplication.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CoreApplication.Controllers
{
    public class CuentaController : Controller
    {
        private readonly CoreDbContext _context;

        public CuentaController(CoreDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login() => View();

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string usuario, string clave)
        {
            var empleado = _context.Empleados.FirstOrDefault(u => u.EmpUsuario == usuario && u.EmpClave == clave && u.EmpRol == "admin");

            if (empleado == null)
            {
                ViewBag.Mensaje = "Credenciales inválidas";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, empleado.EmpNombre ?? "Usuario"),
                new Claim("UsuNum", empleado.EmpNum.ToString())
            };

            var identity = new ClaimsIdentity(claims, "MiCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MiCookieAuth", principal);

            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MiCookieAuth");
            return RedirectToAction("Login");
        }
        public IActionResult AccessDenied() => View();
    }

}
