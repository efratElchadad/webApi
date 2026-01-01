namespace myModels.Interfaces;
public interface IWorker{

public Worker GetId(int id);
// public Worker GetName(String name);
// public bool updateAge(int age,int id);
public bool addWorker(string name,string role,int id);
public void deleteWorker(int id);
}