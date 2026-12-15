namespace TodoServerApp.Data.Interfaces
{
    public interface IDateService
    {
        Task<IEnumerable<Taskitem>> GetAllAsyns();
        Task SaveAsync(Taskitem item);

        Task<Taskitem> getTaskAsync(int id);

        Task DeleteAsync(int id);
    }
}
