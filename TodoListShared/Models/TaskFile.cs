using System;
using System.Collections.Generic;
using System.Text;

namespace TodoListShared.Models
{
    public class TaskFile
    {
        public int Id { get; set; }
        public string? FileName { get; set; }
        public string? ContentType { get; set; }
        public byte[]? FileData { get; set; }

        public int TaskItemId { get; set; }
    }
}
