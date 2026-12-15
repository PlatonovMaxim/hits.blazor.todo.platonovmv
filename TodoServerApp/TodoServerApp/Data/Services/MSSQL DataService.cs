using Microsoft.EntityFrameworkCore;
using TodoServerApp.Data.Interfaces;

namespace TodoServerApp.Data.Services
{
    public class MSSQLDataService(ApplicationDbContext context) : IDateService
    {

        public async Task<IEnumerable<Taskitem>> GetAllAsyns()
        {
            return await context.Taskitems.ToArrayAsync();
        }

        public async Task SaveAsync(Taskitem taskItem)
        {
            if (taskItem.Id == 0)
            {
                taskItem.CreatedDate = DateTime.Now;
                await context.Taskitems.AddAsync(taskItem);
            }
            else
            {
                context.Taskitems.Update(taskItem);
            }
            await context.SaveChangesAsync();
        }

        public async Task<Taskitem> GetTaskAsync(int id)
        {
            return await context.Taskitems.FirstAsync(x => x.Id == id);
        }

        public async Task DeleteAsync(int id)
        {
            var taskItem = await context. Taskitems.FirstAsync(x =>x.Id == id);
            context.Taskitems.Remove(taskItem);
            await context.SaveChangesAsync();
        }

        public Task<Taskitem> getTaskAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
