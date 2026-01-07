using DataAccessLayer.Interfaces;
using System.Text.Json;
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly string _filePath;
    public GenericRepository(string filePath)
    {
        _filePath = filePath;
    }
    private List<T> LoadFromFile()
    {
        if (!File.Exists(_filePath))
            return new List<T>();
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }
    private void SaveToFile(List<T> data)
    {
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }
    public IEnumerable<T> GetAll() => LoadFromFile();
    public T GetById(int id)
    {
        var data = LoadFromFile();
        var prop = typeof(T).GetProperty("Id");
        return data.FirstOrDefault(x => (int)prop!.GetValue(x)! == id)!;
    }
    public void Add(T entity)
    {
        var data = LoadFromFile();
        var prop = typeof(T).GetProperty("Id");
        int maxId = data.Any() ? data.Max(x => (int)prop!.GetValue(x)!) : 0;
        prop!.SetValue(entity, maxId + 1);
        data.Add(entity);
        SaveToFile(data);
    }
    public void Update(T entity)
    {
        var data = LoadFromFile();
        var prop = typeof(T).GetProperty("Id");
        var id = (int)prop!.GetValue(entity)!;
        var index = data.FindIndex(x => (int)prop.GetValue(x)! == id);
        if (index >= 0)
        {
            data[index] = entity;
            SaveToFile(data);
        }
    }
    public void Delete(int id)
    {
        var data = LoadFromFile();
        data.RemoveAll(x => (int)typeof(T).GetProperty("Id")!.GetValue(x)! == id);
        SaveToFile(data);
    }
    public void SetAll(List<T> data)
    {
        SaveToFile(data);
    }
}
