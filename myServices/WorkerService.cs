// using System.Security.Cryptography;
// using Microsoft.AspNetCore.Identity;
// using Microsoft.AspNetCore.Mvc;
// using System;
// using System.Collections.Generic;
using myModels;
using myModels.Interfaces;
using FileServices.Interface; 
namespace myServices;


public class WorkerService:IWorker
{

string path=@"H:\API\MyProject\worker.json";
IFileService<Worker> _file;
public WorkerService(IFileService<Worker> file){
        _file=file;
    }

public Worker GetId(int id){
    List<Worker> workerList = _file.Read(path);
    foreach(var i in workerList){
        if(i.id==id)
          return i;
    }
    return null;
}

 public bool addWorker(string name,string role,int id){
    List<Worker> workerList = _file.Read(path);
    new Worker(name,role,id,32456435);
     return true;
}


public void deleteWorker(int id){
    List<Worker> workerList = _file.Read(path);
    foreach(var i in workerList){
        if(i.id==id){
            workerList.Remove(i);
        // _file=Update(workerList,path);    
        }      
    }
}

// public bool GetNmae(String name){
//     List<Worker> workerList = _file.Read(path);
//     foreach(var i in workerList){
//         if(i.name==name)
//           return i;
//     }
//     return null;
// }

    // public bool updateAge(int age,int id)
    // {
    //    List<Worker> workerList = _file.Read(path);
    //    foreach(var i in workerList){
    //         if(i.id==id)
    //         {
    //             i.age=age;
    //             return true;
    //         }
           
    //     }
    //      return false;
    // }


   
}