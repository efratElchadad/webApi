namespace myModels.Interfaces;

public interface orderManneger{

public orders getById(int id);
public orders getByName(String name);
public bool delitedOrders(int id);
public Task<bool> Post(string _name, int _id,int _phone, CreditDetails credit);
// public bool putOrders(String name,int id);

}