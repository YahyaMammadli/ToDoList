using C_Sharp_App.Models;
using System.Text;
using System.Text.Json;

namespace C_Sharp_App
{
    public class Program
    {
        public static List<Account> Accounts { get; set; } = new();
        private static Account CurrentUser = null;
        private const string DATA_FILE = "todo_data.json";
        
















        #region AllMethods

        static void DisplayMainMenu()
        {
            Console.Write("╔════════════════════════════════════╗\n");
            Console.Write("║        TO-DO LIST MANAGER          ║\n");
            Console.Write("╠════════════════════════════════════╣\n");
            Console.Write("║ 1. Show all users                  ║\n");
            Console.Write("║ 2. Login                           ║\n");
            Console.Write("║ 3. Create new user                 ║\n");
            Console.Write("║ 4. Save data                       ║\n");
            Console.Write("║ 5. Exit                            ║\n");
            Console.Write("╚════════════════════════════════════╝\n");
            Console.Write("\nSelect option: ");
        }

        static void ShowAllUsers()
        {
            Console.Clear();
            Console.Write("╔════════════════════════════════════╗\n");
            Console.Write("║          ALL USERS                 ║\n");
            Console.Write("╠════════════════════════════════════╣\n");

            if (Accounts.Count == 0)
            {
                Console.Write("║ No users found                    ║\n");
            }
            else
            {
                for (int i = 0; i < Accounts.Count; i++)
                {
                    int overdueCount = Accounts[i].Tasks.Count(t => t.IsOverdue);
                    Console.Write($"║ {i + 1}. {Accounts[i].Login.PadRight(15)} " +
                                    $"Tasks: {Accounts[i].Tasks.Count.ToString().PadRight(3)} " +
                                    $"Overdue: {overdueCount.ToString().PadRight(3)} ║\n");
                }
            }

            Console.Write("╚════════════════════════════════════╝\n");
            WaitForUser();
        }

        static void Login()
        {
            Console.Clear();
            Console.Write("╔════════════════════════════════════╗\n");
            Console.Write("║            LOGIN                   ║\n");
            Console.Write("╚════════════════════════════════════╝\n\n");

            Console.Write("Username: ");
            string username = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            Account account = Accounts.FirstOrDefault(a =>
                a.Login.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                a.Password == password);

            if (account != null)
            {
                CurrentUser = account;
                UserMenu();
            }
            else
            {
                Console.Write("\nX Invalid username or password!\n");
                WaitForUser();
            }
        }

        static void CreateNewUser()
        {
            Console.Clear();
            Console.Write("╔════════════════════════════════════╗\n");
            Console.Write("║       CREATE NEW USER              ║\n");
            Console.Write("╚════════════════════════════════════╝\n\n");

            Console.Write("Enter username: ");
            string username = Console.ReadLine().Trim();

            if (Accounts.Any(a => a.Login.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                Console.Write("\nX Username already exists!\n");
                WaitForUser();
                return;
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                Console.Write("\nX Username cannot be empty!\n");
                WaitForUser();
                return;
            }

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            Accounts.Add(new Account(username, password));
            SaveData();
            Console.Write("\nV User created successfully!\n");
            WaitForUser();
        }

        static void UserMenu()
        {
            bool logout = false;
            while (!logout)
            {
                Console.Clear();
                Console.Write("╔══════════════════════════════════════════╗\n");
                Console.Write($"║  WELCOME, {CurrentUser.Login.ToUpper().PadRight(25)} ║\n");
                Console.Write("╠══════════════════════════════════════════╣\n");
                Console.Write("║ 1. Show all tasks                        ║\n");
                Console.Write("║ 2. Show active tasks                     ║\n");
                Console.Write("║ 3. Show completed tasks                  ║\n");
                Console.Write("║ 4. Show overdue tasks                    ║\n");
                Console.Write("║ 5. Add new task                          ║\n");
                Console.Write("║ 6. Add task with specific date           ║\n");
                Console.Write("║ 7. Mark task as completed                ║\n");
                Console.Write("║ 8. Mark task as overdue                  ║\n");
                Console.Write("║ 9. Delete task                           ║\n");
                Console.Write("║ 10. Edit task                            ║\n");
                Console.Write("║ 11. Logout                               ║\n");
                Console.Write("╚══════════════════════════════════════════╝\n");
                Console.Write("\nSelect option: ");

                string choice = Console.ReadLine();
                Console.Write("\n");

                switch (choice)
                {
                    case "1":
                        ShowTasks(CurrentUser.Tasks, "ALL TASKS");
                        break;
                    case "2":
                        ShowTasks(CurrentUser.Tasks.Where(t => !t.IsDone && !t.IsOverdue).ToList(), "ACTIVE TASKS");
                        break;
                    case "3":
                        ShowTasks(CurrentUser.Tasks.Where(t => t.IsDone).ToList(), "COMPLETED TASKS");
                        break;
                    case "4":
                        ShowTasks(CurrentUser.Tasks.Where(t => t.IsOverdue).ToList(), "OVERDUE TASKS");
                        break;
                    case "5":
                        AddTask();
                        break;
                    case "6":
                        AddTaskWithSpecificDate();
                        break;
                    case "7":
                        MarkTaskComplete();
                        break;
                    case "8":
                        MarkTaskOverdue();
                        break;
                    case "9":
                        DeleteTask();
                        break;
                    case "10":
                        EditTask();
                        break;
                    case "11":
                        SaveData();
                        logout = true;
                        CurrentUser = null;
                        break;
                    default:
                        Console.Write("Invalid option!\n");
                        WaitForUser();
                        break;
                }
            }
        }

        static void ShowTasks(List<TaskToDo> tasks, string title)
        {
            Console.Clear();
            Console.Write($"╔══════════════════════════════════════════════════╗\n");
            Console.Write($"║         {title.PadRight(41)} ║\n");
            Console.Write($"╠══════════════════════════════════════════════════╣\n");

            if (tasks.Count == 0)
            {
                Console.Write($"║ No tasks found                               ║\n");
            }
            else
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    if (tasks[i].IsOverdue)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else if (tasks[i].IsDone)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }

                    Console.Write($"║ TASK #{i + 1}: {(tasks[i].IsDone ? "V" : "X")} {tasks[i].Title.PadRight(35)} ║\n");

                    if (tasks[i].IsOverdue)
                    {
                        Console.Write($"║     Due: {tasks[i].EndDate:MM/dd/yyyy HH:mm} - OVERDUE!           ║\n");
                    }
                    else if (tasks[i].IsDone)
                    {
                        Console.Write($"║     Due: {tasks[i].EndDate:MM/dd/yyyy HH:mm} - COMPLETED          ║\n");
                    }
                    else
                    {
                        var timeLeft = tasks[i].EndDate - DateTime.Now;
                        if (timeLeft.TotalDays >= 1)
                        {
                            Console.Write($"║     Due: {tasks[i].EndDate:MM/dd/yyyy HH:mm} - {Math.Ceiling(timeLeft.TotalDays)} days left    ║\n");
                        }
                        else
                        {
                            Console.Write($"║     Due: {tasks[i].EndDate:MM/dd/yyyy HH:mm} - {timeLeft.Hours}h {timeLeft.Minutes}m left ║\n");
                        }
                    }

                    Console.Write($"║     Start: {tasks[i].StartDate:MM/dd/yyyy HH:mm}                    ║\n");
                    Console.Write($"║     ─────────────────────────────────────────── ║\n");

                    Console.ResetColor();
                }
            }

            Console.Write($"╚══════════════════════════════════════════════════╝\n");
            WaitForUser();
        }

        static void AddTask()
        {
            Console.Clear();
            Console.Write("╔════════════════════════════════════╗\n");
            Console.Write("║         ADD NEW TASK               ║\n");
            Console.Write("╚════════════════════════════════════╝\n\n");

            Console.Write("Task title: ");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.Write("\nX Task title cannot be empty!\n");
                WaitForUser();
                return;
            }

            Console.Write("Days to complete (default 3): ");
            string daysInput = Console.ReadLine();

            TaskToDo newTask;
            if (int.TryParse(daysInput, out int days) && days > 0)
            {
                newTask = new TaskToDo(title, days);
            }
            else
            {
                newTask = new TaskToDo(title);
            }

            CurrentUser.AssignTask(newTask);
            SaveData();
            Console.Write("\nV Task added successfully!\n");
            WaitForUser();
        }

        static void AddTaskWithSpecificDate()
        {
            Console.Clear();
            Console.Write("╔══════════════════════════════════════════╗\n");
            Console.Write("║    ADD TASK WITH SPECIFIC DATE           ║\n");
            Console.Write("╚══════════════════════════════════════════╝\n\n");

            Console.Write("Task title: ");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.Write("\nX Task title cannot be empty!\n");
                WaitForUser();
                return;
            }

            DateTime startDate;
            while (true)
            {
                Console.Write("\nSet start date (format: MM/dd/yyyy HH:mm) or press Enter for now: ");
                string startInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(startInput))
                {
                    startDate = DateTime.Now;
                    Console.Write($"V Start date: {startDate:MM/dd/yyyy HH:mm}\n");
                    break;
                }
                else if (DateTime.TryParse(startInput, out startDate))
                {
                    Console.Write($"V Start date: {startDate:MM/dd/yyyy HH:mm}\n");
                    break;
                }
                else
                {
                    Console.Write("X Invalid date format!\n");
                }
            }

            DateTime endDate;
            while (true)
            {
                Console.Write("\nSet deadline (format: MM/dd/yyyy HH:mm): ");
                string endInput = Console.ReadLine();

                if (DateTime.TryParse(endInput, out endDate))
                {
                    if (endDate <= startDate)
                    {
                        Console.Write("X Deadline must be after start date!\n");
                        continue;
                    }
                    Console.Write($"V Deadline: {endDate:MM/dd/yyyy HH:mm}\n");
                    break;
                }
                else
                {
                    Console.Write("X Invalid date format!\n");
                }
            }

            TaskToDo newTask = new TaskToDo(title, startDate, endDate);
            CurrentUser.AssignTask(newTask);
            SaveData();
            Console.Write("\nV Task added successfully!\n");
            WaitForUser();
        }

        static void MarkTaskComplete()
        {
            var activeTasks = CurrentUser.Tasks.Where(t => !t.IsDone).ToList();

            if (activeTasks.Count == 0)
            {
                Console.Write("No active tasks to complete!\n");
                WaitForUser();
                return;
            }

            Console.Clear();
            Console.Write("╔════════════════════════════════════╗\n");
            Console.Write("║       MARK TASK COMPLETE           ║\n");
            Console.Write("╚════════════════════════════════════╝\n\n");

            for (int i = 0; i < activeTasks.Count; i++)
            {
                string status = activeTasks[i].IsOverdue ? "[OVERDUE] " : "";
                Console.Write($"{i + 1}. {status}{activeTasks[i].Title} (Due: {activeTasks[i].EndDate:MM/dd/yyyy HH:mm})\n");
            }

            Console.Write("\nEnter task number: ");
            if (int.TryParse(Console.ReadLine(), out int taskNum) &&
                taskNum > 0 && taskNum <= activeTasks.Count)
            {
                activeTasks[taskNum - 1].IsDone = true;
                SaveData();
                Console.Write("\nV Task marked as completed!\n");
            }
            else
            {
                Console.Write("\nX Invalid task number!\n");
            }

            WaitForUser();
        }

        static void MarkTaskOverdue()
        {
            var tasksToMark = CurrentUser.Tasks.Where(t => !t.IsOverdue && !t.IsDone).ToList();

            if (tasksToMark.Count == 0)
            {
                Console.Write("No tasks to mark as overdue!\n");
                WaitForUser();
                return;
            }

            Console.Clear();
            Console.Write("╔════════════════════════════════════╗\n");
            Console.Write("║       MARK TASK AS OVERDUE         ║\n");
            Console.Write("╚════════════════════════════════════╝\n\n");

            Console.Write("1. Mark specific task\n");
            Console.Write("2. Mark all active tasks as overdue\n");
            Console.Write("\nOption: ");

            string option = Console.ReadLine();

            if (option == "1")
            {
                Console.Write("\nAvailable tasks:\n");
                for (int i = 0; i < tasksToMark.Count; i++)
                {
                    Console.Write($"{i + 1}. {tasksToMark[i].Title} (Due: {tasksToMark[i].EndDate:MM/dd/yyyy HH:mm})\n");
                }

                Console.Write("\nEnter task number: ");
                if (int.TryParse(Console.ReadLine(), out int taskNum) &&
                    taskNum > 0 && taskNum <= tasksToMark.Count)
                {
                    tasksToMark[taskNum - 1].MarkAsOverdue();
                    SaveData();
                    Console.Write("\nV Task marked as overdue!\n");
                }
                else
                {
                    Console.Write("\nX Invalid task number!\n");
                }
            }
            else if (option == "2")
            {
                Console.Write($"\nMark ALL {tasksToMark.Count} tasks as overdue? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    foreach (var task in tasksToMark)
                    {
                        task.MarkAsOverdue();
                    }
                    SaveData();
                    Console.Write($"\nV {tasksToMark.Count} tasks marked as overdue!\n");
                }
                else
                {
                    Console.Write("\nOperation cancelled.\n");
                }
            }
            else
            {
                Console.Write("\nX Invalid option!\n");
            }

            WaitForUser();
        }

        static void DeleteTask()
        {
            if (CurrentUser.Tasks.Count == 0)
            {
                Console.Write("No tasks to delete!\n");
                WaitForUser();
                return;
            }

            Console.Clear();
            Console.Write("╔════════════════════════════════════╗\n");
            Console.Write("║          DELETE TASK               ║\n");
            Console.Write("╚════════════════════════════════════╝\n\n");

            for (int i = 0; i < CurrentUser.Tasks.Count; i++)
            {
                string status = CurrentUser.Tasks[i].IsDone ? "[COMPLETED] " :
                               CurrentUser.Tasks[i].IsOverdue ? "[OVERDUE] " : "[ACTIVE] ";
                Console.Write($"{i + 1}. {status}{CurrentUser.Tasks[i].Title}\n");
            }

            Console.Write("\nEnter task number to delete: ");
            if (int.TryParse(Console.ReadLine(), out int taskNum) &&
                taskNum > 0 && taskNum <= CurrentUser.Tasks.Count)
            {
                Console.Write($"\nDelete '{CurrentUser.Tasks[taskNum - 1].Title}'? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    CurrentUser.Tasks.RemoveAt(taskNum - 1);
                    SaveData();
                    Console.Write("\nV Task deleted!\n");
                }
                else
                {
                    Console.Write("\nDeletion cancelled.\n");
                }
            }
            else
            {
                Console.Write("\nX Invalid task number!\n");
            }

            WaitForUser();
        }

        static void EditTask()
        {
            if (CurrentUser.Tasks.Count == 0)
            {
                Console.Write("No tasks to edit!\n");
                WaitForUser();
                return;
            }

            Console.Clear();
            Console.Write("╔════════════════════════════════════╗\n");
            Console.Write("║           EDIT TASK                ║\n");
            Console.Write("╚════════════════════════════════════╝\n\n");

            for (int i = 0; i < CurrentUser.Tasks.Count; i++)
            {
                string status = CurrentUser.Tasks[i].IsDone ? "[COMPLETED] " :
                               CurrentUser.Tasks[i].IsOverdue ? "[OVERDUE] " : "[ACTIVE] ";
                Console.Write($"{i + 1}. {status}{CurrentUser.Tasks[i].Title}\n");
            }

            Console.Write("\nEnter task number to edit: ");
            if (int.TryParse(Console.ReadLine(), out int taskNum) &&
                taskNum > 0 && taskNum <= CurrentUser.Tasks.Count)
            {
                var task = CurrentUser.Tasks[taskNum - 1];

                Console.Write($"\nCurrent title: {task.Title}\n");
                Console.Write("New title (press Enter to keep): ");
                string newTitle = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(newTitle))
                {
                    task.Title = newTitle;
                }

                Console.Write($"\nCurrent deadline: {task.EndDate:MM/dd/yyyy HH:mm}\n");
                Console.Write("Change deadline? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    Console.Write("\n1. Enter days from now\n");
                    Console.Write("2. Enter specific date\n");
                    Console.Write("Option: ");
                    string option = Console.ReadLine();

                    if (option == "1")
                    {
                        Console.Write("Days from now: ");
                        if (int.TryParse(Console.ReadLine(), out int days) && days > 0)
                        {
                            task.EndDate = DateTime.Now.AddDays(days);
                        }
                    }
                    else if (option == "2")
                    {
                        Console.Write("New deadline (MM/dd/yyyy HH:mm): ");
                        string dateInput = Console.ReadLine();
                        if (DateTime.TryParse(dateInput, out DateTime newDeadline))
                        {
                            task.EndDate = newDeadline;
                        }
                        else
                        {
                            Console.Write("X Invalid date!\n");
                        }
                    }
                }

                SaveData();
                Console.Write("\nV Task updated!\n");
            }
            else
            {
                Console.Write("\nX Invalid task number!\n");
            }

            WaitForUser();
        }


        static void SaveData()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };

            string json = JsonSerializer.Serialize(Accounts, options);

            using (FileStream fileStream = new FileStream(DATA_FILE, FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(fileStream, Encoding.UTF8))
            {
                writer.Write(json);
            }
        }

        static void LoadData()
        {
            if (File.Exists(DATA_FILE))
            {
                using (FileStream fileStream = new FileStream(DATA_FILE, FileMode.Open, FileAccess.Read))
                using (StreamReader reader = new StreamReader(fileStream, Encoding.UTF8))
                {
                    string json = reader.ReadToEnd();

                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    Accounts = JsonSerializer.Deserialize<List<Account>>(json, options);
                }
            }
            else
            {
                CreateSampleData();
            }

            if (Accounts == null)
            {
                Accounts = new List<Account>();
            }
        }

        static void CreateSampleData()
        {
            Accounts = new List<Account>
            {
                new Account("admin", "admin123"),
                new Account("user", "password123"),
                new Account("test", "test123")
            };

            Accounts[0].AssignTask(new TaskToDo("Review project proposal", 2));
            Accounts[0].AssignTask(new TaskToDo("Prepare meeting notes"));
            Accounts[0].AssignTask(new TaskToDo("Update documentation", 5));
            Accounts[0].AssignTask(new TaskToDo("Overdue task example", DateTime.Now.AddDays(-10), DateTime.Now.AddDays(-5)));

            Accounts[1].AssignTask(new TaskToDo("Buy groceries", 1));
            Accounts[1].AssignTask(new TaskToDo("Call dentist", new DateTime(2024, 12, 31, 14, 30, 0)));
            Accounts[1].AssignTask(new TaskToDo("Finish report", 3));

            Accounts[2].AssignTask(new TaskToDo("Learn C#", 30));
            Accounts[2].AssignTask(new TaskToDo("Complete homework", 2));

            SaveData();
        }

        static void WaitForUser()
        {
            Console.Write("\nPress any key to continue...");
            Console.ReadKey();
        }

        #endregion











        static void Main()
        {
            Console.Title = "To-Do List Manager";

            LoadData();

            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                DisplayMainMenu();

                string choice = Console.ReadLine();
                Console.Write("\n");

                switch (choice)
                {
                    case "1":
                        ShowAllUsers();
                        break;
                    case "2":
                        Login();
                        break;
                    case "3":
                        CreateNewUser();
                        break;
                    case "4":
                        SaveData();
                        Console.Write("V Data saved successfully!\n");
                        WaitForUser();
                        break;
                    case "5":
                        SaveData();
                        Console.Write("Goodbye!\n");
                        exit = true;
                        break;
                    default:
                        Console.Write("Invalid option!\n");
                        WaitForUser();
                        break;
                }
            }
        }




    }
}