namespace C_Sharp_App.Models
{
    public class TaskToDo
    {
        public string Title { get; set; } = string.Empty;
        public bool IsDone { get; set; } = false;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now.AddDays(3);

        public bool IsOverdue => !IsDone && EndDate < DateTime.Now;

        public TaskToDo() { }

        public TaskToDo(string title)
        {
            Title = title;
            StartDate = DateTime.Now;
            EndDate = DateTime.Now.AddDays(3);
        }

        public TaskToDo(string title, int daysToSolve)
        {
            Title = title;
            StartDate = DateTime.Now;
            EndDate = DateTime.Now.AddDays(daysToSolve);
        }

        public TaskToDo(string title, DateTime startDate, DateTime endDate)
        {
            Title = title;
            StartDate = startDate;
            EndDate = endDate;
        }

        public TaskToDo(string title, DateTime deadlineDate)
        {
            Title = title;
            StartDate = DateTime.Now;
            EndDate = deadlineDate;
        }

        public void MarkAsOverdue()
        {
            IsDone = false;
            EndDate = DateTime.Now.AddDays(-1);
        }

        public override string ToString()
        {
            var status = IsDone ? "[V]" : "[X]";
            var deadlineStatus = IsOverdue ? "OVERDUE!" : "";
            var timeLeft = EndDate - DateTime.Now;
            var timeText = "";

            if (IsDone)
            {
                timeText = "Completed";
            }
            else if (timeLeft.TotalDays >= 1)
            {
                timeText = $"Days left: {Math.Ceiling(timeLeft.TotalDays)}";
            }
            else if (timeLeft.TotalHours >= 1)
            {
                timeText = $"Hours left: {Math.Ceiling(timeLeft.TotalHours)}";
            }
            else if (timeLeft.TotalMinutes >= 1)
            {
                timeText = $"Minutes left: {Math.Ceiling(timeLeft.TotalMinutes)}";
            }
            else if (IsOverdue)
            {
                timeText = $"Overdue by: {Math.Ceiling(-timeLeft.TotalDays)} days";
            }

            var result = $"┌─────────────────────────────────────\n" +
                        $"│ {status} {Title} {deadlineStatus}\n" +
                        $"│ Status: {(IsDone ? "Completed" : IsOverdue ? "Overdue" : "In Progress")}\n" +
                        $"│ Start: {StartDate:MM/dd/yyyy HH:mm}\n" +
                        $"│ Deadline: {EndDate:MM/dd/yyyy HH:mm}\n" +
                        $"│ {timeText}\n" +
                        $"└─────────────────────────────────────";

            return result;
        }
    }
}