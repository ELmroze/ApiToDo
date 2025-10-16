using ApiToDo.Entities;
using System.Collections.Generic;

namespace ApiToDo.Repositories.Interfaces
{
    public interface IToDoRepository
    {
        public Task<IEnumerable<ToDo>> GetAllAsync();
        public Task<ToDo> GetByIdAsync(int id);

        //show all to do by today, next day and week
        public Task<IEnumerable<ToDo>> GetByTodayAsync();
        public Task<IEnumerable<ToDo>> GetByNextDayAsync();
        public Task<IEnumerable<ToDo>> GetByWeekAsync();

        public Task CreateAsync(ToDo toDo);
        public Task UpdateAsync(ToDo toDo);
        public Task DeleteAsync(int id);

        public Task PatchPercentCompleteAsync(int id, int percentComplete);
        public Task PatchDoneAsync(int id);

        public Task<bool> CheckIfExist(int id);
    }
}
