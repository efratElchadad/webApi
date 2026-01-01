using System;
using System.Collections.Generic;
namespace myModels;

    public class Worker
    {
        public string name{get;set;}
        public string role{get;set;}
        public int id{get;set;}
        public int Password{get;set;}
        public Worker(string name,string role,int id,int Password){
            this.name=name;
            this.role=role;
            this.id=id;
            this.Password=Password;
        }
    }
