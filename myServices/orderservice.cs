using myModels;
using myModels.Interfaces;
using FileServices.Interface;


namespace myServices;
 public class orderServices: orderManneger{
  private orderManneger o;
  IFileService<urriesPizza> _File;
  IpizzaManneger _pizza;

  public orderServices(IFileService<urriesPizza> f,IpizzaManneger p)
  {
    _File=f;
    _pizza=p;
  }
  
    List<orders> ordersList=new List<orders>()
    {
    new orders("elisheva",500,0765445554,new CreditDetails("4567898734562999","1225",654)),
    new orders("sara",501,0765445554,new CreditDetails("4567898788862345","1775",657)),
    new orders("chani",503,0765445554,new CreditDetails("4567898734653345","1665",656)),
    new orders("riki",504,0765445554,new CreditDetails("4567832134562345","1555",653)),
    };


    public orders getById(int id){
        foreach(var i in ordersList){
            if(i.id==id)
              return i;
        }
        return null;
    }

    public orders getByName(String name){
        foreach(var i in ordersList){
            if(i.name==name)
              return i;
        }
        return null;
    }

    public bool delitedOrders(int id){
        foreach(var i in ordersList){
            if(i.id==id){
                ordersList.Remove(i);
                return true;
            }
            return false;        
        }
        return false;
    }
    public async Task<int> Pay(int id,CreditDetails credit){
    await Task.Delay(4000);
    Console.WriteLine("pay...");
    return 80;
    }
    public async Task CreatePizza()
    {
    Console.WriteLine("put the ingredients.....");
    await Task.Delay(4000);
    Console.WriteLine("create dough.....");
    await Task.Delay(4000);
    Console.WriteLine("in the oven.....");
    await Task.Delay(4000);
    Console.WriteLine("the pizza ready...!!!");
    }
    public async Task SentToMail(string _name,int _price, CreditDetails _credit,string _mail){
    string text="orderName:"+_name+"price:"+_price+"CreditDetails:\nNumCreditCard:"+_credit.NumCreditCard+"finallDate:"+_credit.finallDate+"Cvv:"+_credit.Cvv;
    string path=@"H:\API\MyProject\pizza2\mails"+_mail+".txt";
    _File.Create(path,text);
    }

    public async Task<bool> Post(string _name, int _id,int _phone, CreditDetails credit)
    {
        orders o = new orders(_name,_id,_phone,credit);
        ordersList.Add(o);
        Task create=CreatePizza();
        await Task.Delay(8000);
        Task<int> price = Pay(o.id,credit);
        int price1 = await price;  
        string idd = _id.ToString();
        Task sent=SentToMail(_name,price1,credit,idd);
        return true;  
    }
    }
