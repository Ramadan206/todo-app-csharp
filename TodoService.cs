using System.Text.Json;
public class TodoManager
{
    private string filePath = "tasks.json";
    public List<TodoItem> Tasks = new List<TodoItem>();

    public TodoManager()
    {
        LoadFromJson();
    }

    public void AddTask(string title)
    {
        int newId = Tasks.Count + 1;

        TodoItem item = new TodoItem();
        item.Id = newId;
        item.Title = title;
        item.IsCompleted = false;

        Tasks.Add(item);
        SaveToJson();
    }

    public void ShowTasks()
    {
        if (Tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet.");
            return;
        }

        for (int i = 0; i < Tasks.Count; i++)
        {
            string status = Tasks[i].IsCompleted ? "[Done]" : "[Not Done]";
            Console.WriteLine($"{Tasks[i].Id}. {status} {Tasks[i].Title}");
        }
    }

    public void MarkCompleted(int id)
    {
        for (int i = 0; i < Tasks.Count; i++)
        {
            if (Tasks[i].Id == id)
            {
                Tasks[i].IsCompleted = true;
                SaveToJson();
                Console.WriteLine("Task marked as completed.");
                return;
            }
        }

        Console.WriteLine("Task not found.");
    }

    public void DeleteTask(int id)
    {
        for (int i = 0; i < Tasks.Count; i++)
        {
            if (Tasks[i].Id == id)
            {
                Tasks.RemoveAt(i);
                SaveToJson();
                Console.WriteLine("Task deleted.");
                return;
            }
        }

        Console.WriteLine("Task not found.");
    }

    public void SaveToJson()
    {
        try
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;

            string jsonData = JsonSerializer.Serialize(Tasks, options);
            File.WriteAllText(filePath, jsonData);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error saving tasks to JSON: " + ex.Message);
        }
    }

    public void LoadFromJson()
    {
        try
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            string jsonData = File.ReadAllText(filePath);
            if (jsonData == "")
            {
                return;
            }

            List<TodoItem>? loaded = JsonSerializer.Deserialize<List<TodoItem>>(jsonData);
            if (loaded != null)
            {
                Tasks = loaded;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error loading tasks from JSON: " + ex.Message);
        }
    }
}