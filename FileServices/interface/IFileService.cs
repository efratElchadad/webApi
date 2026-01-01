 namespace FileServices.Interface;
  public interface IFileService<T>
  {
    List<T> Read(string path);
    void Write(T obj,string path);
    // void Update(List<T> list, string _path);
    public void Create(string _path,string text);
  }