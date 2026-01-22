using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TodoList.Api.Data;
using TodoList.Api.Entities;
using TodoList.Api.Extensions;
using TodoList.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<TodoListDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddIdentity<User, Role>()
    .AddEntityFrameworkStores<TodoListDbContext>();

builder.Services.AddAuthentication(options =>
    {
        // 1. Khi có Request gửi đến, dùng chuẩn nào để ĐỌC thông tin user? 
        // -> Dùng chuẩn JWT Bearer (đọc token trong Header)
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

        // 2. Khi user chưa đăng nhập mà đòi vào trang cấm, dùng chuẩn nào để TRẢ LỜI/CHẶN lại?
        // -> Dùng chuẩn JWT Bearer (trả về lỗi 401 Unauthorized)
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

        // 3. Nếu không nói rõ dùng cái nào, thì mặc định dùng cái này cho tất cả các việc khác.
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            // Đọc cấu hình từ appsettings.json bằng builder.Configuration
            ValidIssuer = builder.Configuration["JwtIssuer"],
            ValidAudience = builder.Configuration["JwtAudience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSecurityKey"]))
        };
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Đăng ký dịch vụ CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        policy =>
        {
            policy.SetIsOriginAllowed(_ => true) //Cho phép mọi nguồn
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
});

builder.Services.AddTransient<ITaskRepository, TaskRepository>();
builder.Services.AddTransient<IUserRepository, UserRepository>();

var app = builder.Build();

app.MigrateDatabase<TodoListDbContext>((context, services) =>
{
    var logger = services.GetService<ILogger<TodoListDbContextSeed>>();

    // THÊM: new TodoListDbContextSeed()
    new TodoListDbContextSeed().SeedAsync(context, logger).Wait();
});

//Kích hoạt CORS
app.UseCors("CorsPolicy");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
//kiểm tra danh tính
app.UseAuthentication();

//kiểm tra quyền hạn
app.UseAuthorization();

app.MapControllers();

app.Run();
