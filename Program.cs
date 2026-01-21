var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpLogging((o) => {});

var app = builder.Build();

// app.UseRouting();
// app.UseAuthentication();
// app.UseAuthorization();
// app.UseExceptionHandler();

app.Use(async (context, next) => {
    Console.WriteLine("Custom Middleware Executing Before Next");
    await next.Invoke();
    Console.WriteLine("Custom Middleware Executing After Next");
});

//app.UseHttpLogging();
app.MapGet("/", () => "Hello World!");
app.MapGet("/Hello", () => "This is the Hello Route!");

//app.UseEndpoints();

app.Run();