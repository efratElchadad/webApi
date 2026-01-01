namespace myModels.Interfaces;

public interface IpizzaManneger{
public urriesPizza getById(int id);
public urriesPizza getByName(String name);
public bool delitedPizza(int id);
public bool putPizza(String name,int id,bool gluten);
// public void setPizza(string name,int id,bool ifGloten);
public bool postPizza(int id,bool isGlutan);
}