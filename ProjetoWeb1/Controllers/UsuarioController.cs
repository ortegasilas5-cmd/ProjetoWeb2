using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ProjetoWeb1.Interfaces;
using ProjetoWeb1.Models;
using ProjetoWeb1.Repositorios;

namespace ProjetoWeb1.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public UsuarioController(IUsuarioRepositorio usuarioRepositorio)

        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult>Login(LoginViewModel usermodel)

        {
            if(!ModelState.IsValid) return View(usermodel);
            var usuario = _usuarioRepositorio.Validar(usermodel.Email, usermodel.Senha);

            if (usuario != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, usermodel.Nome) ,
                    new Claim(ClaimTypes.Email, usermodel.Email) ,
                    new Claim("NivelAcesso", usermodel.Nivel),
                    new Claim("Usuario", usermodel.Id.ToString())
                };

                var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identidade),
                    new AuthenticationProperties { IsPersistent = false });

                return RedirectToAction("Index", "Home");

            }
            ModelState.AddModelError("", "Email ou senha invalido");
            return View(usermodel);
                    
            }
        public async Task<IActionResult> Sair()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }


        

        public IActionResult Index()
        {
            return View();
        }
    }
}
