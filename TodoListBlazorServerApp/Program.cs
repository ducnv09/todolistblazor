using Blazored.LocalStorage;
using Blazored.Toast;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TodoListBlazorServerApp;
using TodoListBlazorServerApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

//AddTransient: mọi lần gọi sẽ tạo 1 bản copy mới, dùng xong thì bị hủy
//AddScoped: trong cùng 1 phiên làm việc (session) thì dùng chung 1 bản copy, khác session sẽ khác bản copy
//AddSingleton: tất cả các phiên làm việc đều dùng chung 1 bản copy

builder.Services.AddBlazoredToast();

builder.Services.AddScoped<ITaskApiClient, TaskApiClient>();
builder.Services.AddScoped<IUserApiClient, UserApiClient>();

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<AuthenticationStateProvider, ApiAuthenticationStateProvider>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped(sp => 
{
    var config = sp.GetRequiredService<IConfiguration>();
    var apiBaseUrl = config["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;
    return new HttpClient { BaseAddress = new Uri(apiBaseUrl) };
});

await builder.Build().RunAsync();
