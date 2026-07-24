using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Login.Data;
using Login.Services;

var builder = WebApplication.CreateBuilder(args);

var porta = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(porta))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{porta}");
}
// 1. Configurar DbConte
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. Registar os serviços do Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Regras simplificadas para facilitações em ambiente de aula
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.SignIn.RequireConfirmedEmail = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// 3. Registar o serviço de Email
builder.Services.AddScoped<IEmailSender, EmailSender>();

builder.Services.AddControllersWithViews();

// 3. Ativar suporte a Session (necessário para o Carrinho de compras)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// 4. Session tem de vir depois de UseRouting() e antes de UseAuthorization()
app.UseSession();

// 5. ATENÇÃO À ORDEM: Autenticação ANTES da Autorização
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();