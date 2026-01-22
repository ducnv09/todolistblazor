//repository để tách riêng entity framework code khỏi các phần khác của ứng dụng
using TodoList.Models;
using TodoList.Models.SeedWork;

namespace TodoList.Api.Repositories
{
    public interface ITaskRepository
    {
        Task<PagedList<Entities.Task>> GetTaskList(TaskListSearch taskListSearch);
        Task<PagedList<Entities.Task>> GetTaskListByUserId(Guid userId, TaskListSearch taskListSearch);

        Task<Entities.Task> Create(Entities.Task task);

        Task<Entities.Task> Update(Entities.Task task);

        Task<Entities.Task> Delete(Entities.Task task);

        Task<Entities.Task> GetById(Guid id);
    }
}
