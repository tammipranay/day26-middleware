var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


//Exceptional middleware

app.UseExceptionHandler("/error");

//Static files middleware (before routing)
app.UseStaticFiles();

//Middleaware 1: logs all requests

app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next.Invoke();
});


// Middleware 2: simple auth check
app.Use(async (context, next) =>
{   
    if(context.Request.Query.TryGetValue("auth", out var authkey) && (authkey=="secret"))
    {
        await next();
    }
    else 
    {
        context.Response.StatusCode = 401; //unauthorized
        await context.Response.WriteAsync("Unauthorized");
    }
});

app.MapGet("/", () => "Hello World!");
app.MapGet("/error", () => "An error occurred...");

app.Run();
