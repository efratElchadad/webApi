// using System.Security.Cryptography;_worker
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using myModels;
using myModels.Interfaces;
namespace pizza2;


public class WorkerService:BaseController
{
 IWorker _worker;
 public WorkerService(IWorker worker1){
 _worker=worker1;
 }


[Route("[action]/{id}")]
[HttpGet]
[Authorize(Policy="Admin")]
public IActionResult GetId(int id){
    var p = _worker.GetId(id);
    if (p!=null)
        return Ok("ok");

    return NotFound("the id not found in the list");
}

    [Route("[action]/{id}")]
    [HttpDelete]
    [Authorize(Policy="Admin")]
    public void deleteWorker(int id)
    {  _worker.deleteWorker(id);
      
    }
// [Route("[controller]/getByName/{name}")]
// [HttpGet]

//     // public Worker GetNmae(string name)
//     // {
//     //     foreach(var i in workerList)
//     //     {
//     //         if(i.name==name)
//     //         {
//     //             return i;
//     //         }
            
//     //     }
//     //     return null;
//     // }

//     public bool updateAge(int age,int id)
//     {
//         return _worker.updateAge(age, id);
        
//     }
//     //  public bool addWorker(string name,int age,int id)
//     // {
//     //     workerList.Add(new Worker(name,age,id));
//     //     return  true;
//     // }


//     // public override bool Equals(object? obj)
//     // {
//     //     return obj is WorkerService service &&
//     //            EqualityComparer<orderManneger>.Default.Equals(_worker, service._workeManneger);
//     // }
}