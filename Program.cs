class Program
{
        static void Main(string[] args)
    {
        TodoManager manager = new TodoManager();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- To-Do App ---");
            Console.WriteLine("1. Add task");
            Console.WriteLine("2. View tasks");
            Console.WriteLine("3. Mark task as completed");
            Console.WriteLine("4. Delete task");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Enter task title: ");
                string? title = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(title))
                {
                    manager.AddTask(title);
                    Console.WriteLine("Task added.");
                }
                else
                {
                    Console.WriteLine("Title cannot be empty.");
                }
            }
            else if (choice == "2")
            {
                manager.ShowTasks();
            }
            else if (choice == "3")
            {
                Console.Write("Enter task ID: ");
                string? input = Console.ReadLine();
                int id;

                if (int.TryParse(input, out id))
                {
                    manager.MarkCompleted(id);
                }
                else
                {
                    Console.WriteLine("Please enter a valid number.");
                }
            }
            else if (choice == "4")
            {
                Console.Write("Enter task ID to delete: ");
                string? input = Console.ReadLine();
                int id;

                if (int.TryParse(input, out id))
                {
                    manager.DeleteTask(id);
                }
                else
                {
                    Console.WriteLine("Please enter a valid number.");
                }
            }
            else if (choice == "5")
            {
                running = false;
                Console.WriteLine("Bye!");
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }
    }
}