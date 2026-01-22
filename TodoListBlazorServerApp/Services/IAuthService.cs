using TodoList.Models;

namespace TodoListBlazorServerApp.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> Login(LoginRequest lognRequest);

        Task Logout();
    }
}
