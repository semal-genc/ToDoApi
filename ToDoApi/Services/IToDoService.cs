using ToDoApi.Models;

namespace ToDoApi.Services
{
    public interface IToDoService
    {
        List<ToDo> GetAll();
        ToDo? GetById(int id);
        ToDo Add(ToDo toDo);
        ToDo? Update(int id, ToDo toDo);
        bool Delete(int id);
    }
}