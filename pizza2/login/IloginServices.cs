using myModels;

namespace Login.Interfaces;

public interface ILoginService{
    public Worker isExist(String name, int Password);
}
