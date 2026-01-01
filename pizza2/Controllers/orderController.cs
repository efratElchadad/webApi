using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using myModels.Interfaces;
using myModels;
namespace pizza2.Controllers;

public class orderController : BaseController{
 orderManneger _orderManneger;
 public orderController(orderManneger order1){
 _orderManneger=order1;
 }
[Route("[action]/{id}")]
[HttpGet]


public IActionResult getByIdOrder(int id){
    var p = _orderManneger.getById(id);
    if (p!=null)
        return Ok("ok");

    return NotFound("the id not found in the list");
}



[Route("[controller]/getByName/{name}")]
[HttpGet]

public IActionResult getByName(String name){
    var p = _orderManneger.getByName(name);
    if (p!=null)
          return Ok("ok");
    return NotFound("the name not found in the list");
}

[Route("[action]/{id}")]
[HttpGet]

public IActionResult delitedOrders(int id){
    var p = _orderManneger.delitedOrders(id);  
     if (p!=null)
            return Ok("the remove succes");
        return NotFound("this id didnt found");    
        // throw new Exception("this id didnt found");    
}

[Route("[action]")]
[HttpPost]
public async Task<IActionResult> Post(string _name, int id,int _phone, string NumCreditCard,string finallDate,int Cvv){
CreditDetails credit=new CreditDetails(NumCreditCard,finallDate,Cvv);
var add=await _orderManneger.Post(_name,id,_phone,credit);
if(add)
   return Ok();
return NotFound();
}
}