using Microsoft.AspNetCore.Mvc;

namespace TagHelpers.Controllers
{
    public class AccountController : Controller
    {
        [Route("/")]
        [Route("Account")]
        [Route("Account/Login")]
        public ViewResult Login()
        {
            return View();
        }
        [Route("Account/Index")]
        public ViewResult Index()
        {
            return View();
        }
        [Route("Account/Register")]
        public ViewResult Register()
        {
            return View();
        }
    }
}
