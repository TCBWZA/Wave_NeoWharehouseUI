using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5143");
});
builder.Services.AddScoped<NeoWharehouseUI.Services.CustomerService>();
builder.Services.AddScoped<NeoWharehouseUI.Services.OrderService>();
builder.Services.AddScoped<NeoWharehouseUI.Services.ProductService>();
builder.Services.AddScoped<NeoWharehouseUI.Services.SupplierService>();
builder.Services.AddScoped<NeoWharehouseUI.Services.TelephoneNumberService>();
builder.Services.AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<NeoWharehouseUI.Validators.CreateOrderDtoValidator>());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
