using ApiToDo.Data;
using ApiToDo.Entities;
using ApiToDo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ApiToDo.Repositories
{
    public class ToDoRepository : IToDoRepository
    {
        private readonly DataContext _context;
        public ToDoRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ToDo>> GetAllAsync()
        {
            return await _context.ToDos.ToListAsync();
        }

        public async Task<ToDo> GetByIdAsync(int id)
        {
            return await _context.ToDos.SingleOrDefaultAsync(t=>t.Id == id);
        }

        public async Task<IEnumerable<ToDo>> GetByTodayAsync()//take all todo which have expiry date today
        {
            return await _context.ToDos
                .Where(t => t.ExpiryDate.Date == DateTime.Today)
                .ToListAsync();
        }

        public async Task<IEnumerable<ToDo>> GetByNextDayAsync()//take all todo which have expiry date next day
        {
            return await _context.ToDos
                .Where(t => t.ExpiryDate.Date == DateTime.Today.AddDays(1))
                .ToListAsync();
        }

        public async Task<IEnumerable<ToDo>> GetByWeekAsync()//take all todos which have expire the next 7 days
        {
            return await _context.ToDos
                .Where(t => t.ExpiryDate.Date <= DateTime.Now.AddDays(7).Date)
                .ToListAsync();
        }

        public async Task CreateAsync(ToDo toDo)
        {
            _context.ToDos.Add(toDo);
            await _context.SaveChangesAsync();
        }
        public Task UpdateAsync(ToDo toDo)
        {
            _context.ToDos.Update(toDo);
            return _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var pet = await _context.ToDos.SingleOrDefaultAsync(p => p.Id == id);
            _context.ToDos.Remove(pet);
            await _context.SaveChangesAsync();
        }

        public async Task PatchPercentCompleteAsync(int id, int percentComplete)
        {
            var todo=await _context.ToDos.FindAsync(id);
            todo.PercentComplete = percentComplete;
            await _context.SaveChangesAsync();
            if (percentComplete == 100)
                await PatchDoneAsync(id);

        }
        public async Task PatchDoneAsync(int id)
        {
            var todo = await _context.ToDos.FindAsync(id);
            todo.IsDone = true;
            await _context.SaveChangesAsync();
        }


        //the function checks whether a given task exists and executes it in such a way that it does not cause errors
        public async Task<bool> CheckIfExist(int id)
        {
           return await _context.ToDos.AnyAsync(t => t.Id == id);//if exist it send true
        }
    }
}
