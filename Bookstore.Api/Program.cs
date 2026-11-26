using Bookstore.Api.Books;

var builder = WebApplication.CreateBuilder(args);

// Services: everything the app can inject, registered in the dependency injection container.
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();

var app = builder.Build();

// Middleware pipeline: every request passes through these, in this order.
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.MapBookEndpoints();

app.Run();