using System;
using System.Collections.Generic;
using myModels;
namespace myModels;

public class orders{
public String name{get; set;}
public int id{get; set;}
public int phone{get; set;}
public CreditDetails credit{get;set;}
public orders(String _name,int _id,int _phone,CreditDetails credit){
    this.id=_id;
    this.name=_name;
    this.phone=_phone;
    this.credit=credit;
}
}