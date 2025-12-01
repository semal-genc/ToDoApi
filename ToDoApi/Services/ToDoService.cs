using ToDoApi.Models;

namespace ToDoApi.Services
{
    public class ToDoService : IToDoService
    {
        private readonly List<ToDo> _todos = new();

        public ToDoService()
        {
            _todos.Add(new ToDo { Id = 1, Title = "Learn C#", IsCompleted = false, DueDate = new DateOnly(2025, 12, 10) });
            _todos.Add(new ToDo { Id = 2, Title = "Build API", IsCompleted = true, DueDate = new DateOnly(2025, 12, 15) });
            _todos.Add(new ToDo { Id = 3, Title = "Test Postman", IsCompleted = false, DueDate = new DateOnly(2025, 12, 12) });
        }

        public List<ToDo> GetAll()
        {
            return _todos;
        }

        public ToDo? GetById(int id)
        {
            return _todos.FirstOrDefault(x => x.Id == id);
        }

        public ToDo Add(ToDo toDo)
        {
            toDo.Id = _todos.Count == 0 ? 1 : _todos.Max(x => x.Id) + 1;
            _todos.Add(toDo);
            return toDo;
        }

        public ToDo? Update(int id, ToDo updateToDo)
        {
            var existing = _todos.FirstOrDefault(x => x.Id == id);
            if (existing == null) return null;

            existing.Title = updateToDo.Title;
            existing.IsCompleted = updateToDo.IsCompleted;
            existing.DueDate = updateToDo.DueDate;

            return existing;
        }

        public bool Delete(int id)
        {
            var toDo = _todos.FirstOrDefault(x => x.Id == id);
            if (toDo == null) return false;

            _todos.Remove(toDo);
            return true;
        }
    }
}