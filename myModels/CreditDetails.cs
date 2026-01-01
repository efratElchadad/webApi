using System;
using System.Collections.Generic;

namespace myModels;
public class CreditDetails{

    public string NumCreditCard{get;set;}
    public string finallDate{get;set;}
    public int Cvv{get;set;}
    public CreditDetails(string NumCreditCard,string finallDate,int Cvv){
        this.NumCreditCard=NumCreditCard;
        this.finallDate=finallDate;
        this.Cvv=Cvv;
    }
}