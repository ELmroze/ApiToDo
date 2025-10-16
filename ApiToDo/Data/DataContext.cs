using ApiToDo.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiToDo.Data
{
    public class DataContext: DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        public DbSet<ToDo> ToDos { get; set; }
    }
}
