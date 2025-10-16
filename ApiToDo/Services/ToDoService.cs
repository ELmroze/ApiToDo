using ApiToDo.Entities;
using ApiToDo.Models;
using ApiToDo.Repositories.Interfaces;
using ApiToDo.Services.Interfaces;

namespace ApiToDo.Services
{
    public class ToDoService : IToDoService
    {
        public readonly IToDoRepository _toDoRepository;
        public ToDoService(IToDoRepository toDoRepository)
        {
            _toDoRepository = toDoRepository;
        }

        public async Task<IEnumerable<ToDo>> GetAllAsync()
        {
            return await _toDoRepository.GetAllAsync();
        }

        public async Task<ToDo> GetByIdAsync(int id)
        {
            return await _toDoRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<ToDo>> GetByNextDayAsync()
        {
            return await _toDoRepository.GetByNextDayAsync();
        }
        public async Task<IEnumerable<ToDo>> GetByTodayAsync()
        {
            return await _toDoRepository.GetByTodayAsync();
        }
        public async Task<IEnumerable<ToDo>> GetByWeekAsync()
        {
            return await _toDoRepository.GetByWeekAsync();
        }

        public async Task<ToDo> CreateAsync(ToDoDto toDoDto)
        {
            ToDo toDo = new ToDo(toDoDto.Title, toDoDto.Description, toDoDto.ExpiryDate);
            await _toDoRepository.CreateAsync(toDo);
            return await Task.FromResult(toDo);
        }
        public async Task UpdateAsync(ToDo toDo)
        {
            await _toDoRepository.UpdateAsync(toDo);
        }
        public async Task DeleteAsync(int id)
        {
            await _toDoRepository.DeleteAsync(id);
        }

        public async Task PatchPercentCompleteAsync(int id, int percentComplete)
        {
            await _toDoRepository.PatchPercentCompleteAsync(id, percentComplete);
        }

        public async Task PatchDoneAsync(int id)
        {
            await _toDoRepository.PatchDoneAsync(id);
        }

        public async Task<bool> CheckIfExist(int id)
        {
            return await _toDoRepository.CheckIfExist(id);
        }
    }
}
