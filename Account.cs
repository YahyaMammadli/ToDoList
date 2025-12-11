using System.Text;

namespace C_Sharp_App.Models
{
    public class Account
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public List<TaskToDo> Tasks { get; set; }

        public void AssignTask(TaskToDo newTask)
        {
            Tasks.Add(newTask);
        }

        public Account()
        {
            Login = string.Empty;
            Password = "";
            Tasks = new();
        }

        public Account(string login, string password)
        {
            Login = login;
            Password = password;
            Tasks = new();
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"{Login} | {Password}\n\n");

            for (int i = 0; i < Tasks.Count; i++)
            {
                sb.Append($"{Tasks[i].ToString()}\n");
            }

            return sb.ToString();
        }
    }
}