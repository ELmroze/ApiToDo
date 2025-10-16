using ApiToDo.Entities;
using ApiToDo.Models;

namespace ApiToDo.Services.Interfaces
{
    public interface IToDoService
    {
        public Task<IEnumerable<ToDo>> GetAllAsync();
        public Task<ToDo> GetByIdAsync(int id);

        //show all to do by today, next day and week
        public Task<IEnumerable<ToDo>> GetByTodayAsync();
        public Task<IEnumerable<ToDo>> GetByNextDayAsync();
        public Task<IEnumerable<ToDo>> GetByWeekAsync();

        public Task<ToDo> CreateAsync(ToDoDto toDoDto);
        public Task UpdateAsync(ToDo toDo);
        public Task DeleteAsync(int id);

        public Task PatchPercentCompleteAsync(int id, int percentComplete);
        public Task PatchDoneAsync(int id);

        public Task<bool> CheckIfExist(int id);
    }
}
