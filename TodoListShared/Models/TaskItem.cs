using TodoListShared.Models;

namespace TodoListShared.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int ParentId { get; set; }
        public Boolean IsCompleted { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }

        public List<TaskFile> TaskFiles { get; set; } = new List<TaskFile>();
    }
}
