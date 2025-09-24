using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Redis_React_practice;
using Redis_React_practice.DataCash;
using Redis_React_practice.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<ILookupCacheService, LookupCacheService>();
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnectionStrings")));
builder.Services.AddTransient<StaticUserCharacter>();
builder.Services.AddStackExchangeRedisCache(options =>
{
	options.Configuration = builder.Configuration.GetConnectionString("RedisHost");
	options.InstanceName = builder.Configuration.GetConnectionString("RedisKey");
});
var app = builder.Build();
app.MapControllerRoute(
	name: "socks", pattern: "{controller=Socks}/{action=Index}/{id?}");
app.MapControllerRoute(
	name: "default", pattern: "{controller=Users}/{action=Index}/{id?}");


//app.MapGet("/user/{id}", async (int id, StaticUserCharacter staticusercharacter) =>
//	{
//	User? user = await staticusercharacter.GetUser(id);

//	if (user != null) return $"User {user.Name} Id {user.Id} Age {user.Age}"; 
//	return "User not found";
//});
//app.MapGet("/", () => "Hello World!");

app.Run();
