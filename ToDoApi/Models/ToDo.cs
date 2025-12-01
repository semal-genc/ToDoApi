namespace ToDoApi.Models
{
    public class ToDo
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public bool IsCompleted { get; set; }
        public DateOnly? DueDate { get; set; }
    }
}