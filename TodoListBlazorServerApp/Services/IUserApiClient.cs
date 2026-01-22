using TodoList.Models;

namespace TodoListBlazorServerApp.Services
{
    public interface IUserApiClient
    {
        Task<List<AssigneeDto>> GetAssignees();
    }
}
