using myModels;
using myModels.Interfaces;
using FileServices;
using FileServices.Interface;

namespace myServices;


public class pizzservice:IpizzaManneger{

    string path = @"H:\API\MyProject\pizza.json";
    IFileService<urriesPizza> _file;
    public pizzservice(IFileService<urriesPizza> file){
        _file=file;
    }

public urriesPizza getById(int id){
    List<urriesPizza> pizzaList = _file.Read(path);
    foreach(var i in pizzaList){
        if(i.id==id)
          return i;
    }
    return null;
}

public urriesPizza getByName(String name){
    List<urriesPizza> pizzaList = _file.Read(path);
    foreach(var i in pizzaList){
        if(i.name==name)
          return i;
    }
    return null;
}

public bool delitedPizza(int id){
    List<urriesPizza> pizzaList = _file.Read(path);
    foreach(var i in pizzaList){
        if(i.id==id){
            pizzaList.Remove(i);
            return true;
        }
        return false;        
    }
    return false; 
}

public bool putPizza(String name,int id,bool gluten){
    List<urriesPizza> pizzaList = _file.Read(path);
    new urriesPizza(name,id,gluten);
     return true;
}
public bool postPizza(int id,bool isGlutan){
    List<urriesPizza> pizzaList = _file.Read(path);
    foreach(var i in pizzaList){
        if(i.id==id){
            i.isGlutan=isGlutan;
        }
        return true;   
    }
    return false;
}
}