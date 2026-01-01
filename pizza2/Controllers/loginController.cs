using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using myPizzaStore.Login;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myModels;
using myServices;
using Microsoft.Extensions.Logging;
using Login.Interfaces;

namespace myPizzaStore.Controllers

{

    [Route("[controller]")]
    public class LoginController : Controller
    {

ILoginService _login; 
    public LoginController(ILoginService login)
    {
        _login = login;
    }

    [HttpPost]
    [Route("[action]")]
    public ActionResult<String> Login(string name, int Password)
    {
        var u=_login.isExist(name, Password) ;

        if (u == null)
        {
            return Unauthorized();
        }

         var claims = new List<Claim>
     {
         new Claim("role", u.role),
     };

        var token = tokenPizza.GetToken(claims);


        return new OkObjectResult(tokenPizza.WriteToken(token));
    }

    
    }

}



//     [HttpPost]
    //     [Route("[action]")]
    //     [Authorize(Policy = "Admin")]
    //     public IActionResult GenerateBadge(Agent Agent)
    //     {

    //         var claims = new List<Claim>
    //   {
    //       new Claim("role", "Agent"),
    //       new Claim("ClearanceLevel", Agent.ClearanceLevel.ToString()),
    //   };

    //         var token = FbiTokenService.GetToken(claims);

    //         return new OkObjectResult(FbiTokenService.WriteToken(token));
    //     }














// using System;
// using System.Collections.Generic;
// using System.Diagnostics;
// using System.Linq;
// using System.Security.Claims;
// using System.Threading.Tasks;
// using pizza2.myServices;
// // using fbi.Models;
// // using fbi.Service;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;

// namespace pizza2.Controllers
// {
//     [Route("[controller]")]
//     public class LoginController : Controller
//     {
//         private readonly ILogger<LoginController> _logger;

//         public LoginController(ILogger<LoginController> logger)
//         {
//             _logger = logger;
//         }

//         [HttpPost]
//         [Route("[action]")]
//         public ActionResult<String> Login([FromBody] User User)
//         {

//             var dt = DateTime.Now;

//             if (User.Username != "Wray"
//             || User.Password != "W2023!")
//             {
//                 return Unauthorized();
//             }

//             var claims = new List<Claim>
//      {
//          new Claim("role", "Admin"),
//          new Claim("name","john"),
//          new Claim("brithdatae","")
//      };

//             var token = loginService.csg.GetToken(claims);

//             return new OkObjectResult(loginService.WriteToken(token));
//         }

//         [HttpPost]
//         [Route("[action]")]
//         [Authorize(Policy = "Admin")]
//         public IActionResult GenerateBadge( Agent Agent)
//         {

//             var claims = new List<Claim>
//       {
//           new Claim("role", "Agent"),
//           new Claim("ClearanceLevel", Agent.ClearanceLevel.ToString()),
//       };

//             var token = loginService.GetToken(claims);

//             return new OkObjectResult(loginService.WriteToken(token));
//         }
//     }
// }