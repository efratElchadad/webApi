using System.Net;
using System.Security.AccessControl;
using System.IO;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using FileServices.Interface;
namespace FileServices;

public class ReadWrite<T>:IFileService<T>
{
    public List<T> Read(string path)
    {
        var list = new List<T>();
        var text = File.ReadAllText(path);
        if (!string.IsNullOrEmpty(text))
        {
            list = JsonConvert.DeserializeObject<List<T>>(text);
        }
        return list;
    }
    public void Write(T obj, string path)
    {
        var list = Read(path);
        list.Add(obj);
        File.WriteAllText(path, JsonConvert.SerializeObject(list));
    }

public void Create(string path, string text)
{
    // If the file does not exist, create it and write the text
    if (!File.Exists(path))
    {
        using (var tw = new StreamWriter(path))
        {
            tw.WriteLine(text);
        }
    }
    else // If the file exists, you can choose to append or overwrite
    {
        using (var tw = new StreamWriter(path, append: true)) // Set append to true to add text
        {
            tw.WriteLine(text);
        }
    }
}
}


