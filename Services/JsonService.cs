using System.Text.Json;

namespace RoomDesk.Services
{
    public class JsonService<T> where T : class
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options;

        public JsonService(string fileName)
        {
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            _filePath = Path.Combine(dataFolder, fileName);
            _options = new JsonSerializerOptions { WriteIndented = true };
        }

        public List<T> GetAll()
        {
            if (!File.Exists(_filePath))
                return new List<T>();

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<T>>(json, _options) ?? new List<T>();
        }

        public void SaveAll(List<T> items)
        {
            string json = JsonSerializer.Serialize(items, _options);
            File.WriteAllText(_filePath, json);
        }

        public T? GetById(Func<T, int> idSelector, int id)
        {
            return GetAll().FirstOrDefault(item => idSelector(item) == id);
        }

        public void Add(T item, Func<T, int> idSelector)
        {
            var items = GetAll();
            int newId = items.Count > 0 ? items.Max(idSelector) + 1 : 1;

            var prop = typeof(T).GetProperty("Id");
            if (prop != null && prop.CanWrite)
                prop.SetValue(item, newId);

            items.Add(item);
            SaveAll(items);
        }

        public void Update(T item, Func<T, int> idSelector)
        {
            var items = GetAll();
            int id = idSelector(item);
            int index = items.FindIndex(i => idSelector(i) == id);

            if (index >= 0)
            {
                items[index] = item;
                SaveAll(items);
            }
        }

        public void Delete(Func<T, int> idSelector, int id)
        {
            var items = GetAll();
            items.RemoveAll(i => idSelector(i) == id);
            SaveAll(items);
        }

        public int GetNextId(Func<T, int> idSelector)
        {
            var items = GetAll();
            return items.Count > 0 ? items.Max(idSelector) + 1 : 1;
        }
    }
}
