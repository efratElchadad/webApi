using myModels;
using myModels.Interfaces;
using FileServices;
using FileServices.Interface;
using Login.Interfaces;
using myModels;

namespace Login.service;

public class loginService:ILoginService{
IFileService<Worker> _file;
public loginService(IFileService<Worker> f){
    _file=f;
}

public Worker isExist(String name, int Password)
{
var WorkerList=_file.Read(@"H:/API/MyProject/worker.json");
foreach(var w in WorkerList)
{
    if(w.name==name)
       if(w.Password==Password)
           return w;
       else
           return null;
}
  return null;
}  

}





// using System.IdentityModel.Tokens.Jwt;
// using System.Security.Claims;
// using System.Text;
// using Microsoft.IdentityModel.Tokens;
// #pragma warning disable IDE0055
// namespace pizza2.login{

// public class FbiTokenService
//     {
//         private static SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("we learn web api now"));
//         private static string issuer = "https://fbi-demo.com";
//         public static SecurityToken GetToken(List<Claim> claims) =>
//             new JwtSecurityToken(
//                 issuer,
//                 issuer,
//                 claims,
//                 expires: DateTime.Now.AddDays(30.0),
//                 signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
//             );
//         //declare the validation will be checked on the recived token
//         public static TokenValidationParameters GetTokenValidationParameters() =>
//             new TokenValidationParameters
//             {
//                 ValidIssuer = issuer,
//                 ValidAudience = issuer,
//                 IssuerSigningKey = key,

//                 ClockSkew = TimeSpan.Zero // remove delay of token when expire
//             };

//         public static string WriteToken(SecurityToken token) =>
//             new JwtSecurityTokenHandler().WriteToken(token);
//     }
// }














