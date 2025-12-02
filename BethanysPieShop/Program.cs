using BethanysPieShop.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;
using System.Globalization;




var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("BethanysPieShopDbContextConnection") ?? throw new InvalidOperationException("Connection string 'BethanysPieShopDbContextConnection' not found.");

/* ADD SERVICES HERE */ // ici l'ordre d'ajout des services nest pas important
 
builder.Services.AddScoped<IPieRepository, PieRepository>(); // ajout dependance d injection pour PieRepository
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>(); //ajout dependance d injection pour CategoryRepository
builder.Services.AddScoped<IOrderRepository, OrderRepository>(); // ajout dependance d injection pour OrderRepository

builder.Services.AddScoped<IShoppingCart, ShoppingCart>(sp => ShoppingCart.GetCart(sp)); // sp= service provider
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor(); 

// permet d'activer l'approche MVC (Model-View-Controller)
builder.Services.AddControllersWithViews();

// permet d'activer l'approche Razor Pages
builder.Services.AddRazorPages();

// permet d'ajouter le service pour acceder a la base de donnee

/*builder.Services.AddDbContext<BethanysPieShopDbContext>(options => {
    options.UseSqlServer(
        builder.Configuration["ConnectionStrings:BethanysPieShopDbContextConnection"]);
});*/

builder.Services.AddDbContext<BethanysPieShopDbContext>(options => {
    options.UseSqlServer(connectionString);
});


builder.Services.AddDefaultIdentity<IdentityUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<BethanysPieShopDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.LoginPath = "/Login";
    
   
  
});

// permet d'activer l'approche API en utilisant les controllers. Le builder.Services.AddControllers() n'est pas necessaire si
// le builder.Services.AddControllersWithViews() est deja present pour le MVC
builder.Services.AddControllers().
    AddJsonOptions(options => 
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles; // permet d'eviter une boucle infinite lors de la serialization Json lorsqu'on a une one to many relationship (Categories et Pies )
    });
/*------------------------------------------*/

var app = builder.Build();

/* ADD MIDDLEWARE HERE */ // ici l'ordre d'ajout des middleware est important


// s'occupe de gerer les requetes pour les fichiers statiques qui se trouve
// dans wwwroot folder tels que : imag.jpg, fichier.css, javascript.js...
app.UseStaticFiles();

// s'occupe de rajouter une session a notre application pour ameliorer l experience
// utilisateur lorsque notre application a besoin d avoir les infos
// de l utilisateur tel que le shopping Cart, user account
app.UseSession();

// permet de gerer les logging des users
app.UseAuthentication();
app.UseAuthorization();

if(app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // permet de voir les erreurs lors de l'execution de l'application en mode Development
}

// permet de gerer les requete sur le controller
// et de naviguer entre les pages (views) dans notre application
app.MapDefaultControllerRoute(); //route par default: "{controller=Home}/{action=Index}/{id?}" peut etre aussi ecrit comme ca:
//app.MapDefaultControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

// permet de gerer le routing requis pour creer des API. Le app.MapControllers()
// n'est pas necessaire si le app.MapDefaultControllerRoute() (au dessus) est deja present pour le MVC
app.MapControllers();

// ajout de middleware pour Razor Pages
app.MapRazorPages();

DbInitializer.Seed(app);

using (var scope = app.Services.CreateScope())
{ 
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    //seed roles
    var roles = new[] { "Admin", "Basic"};

    // if user.id = 1 alors role = admin. et le reste, role sera egale a user

   

    foreach (var role in roles)
    {
        if(!(await roleManager.RoleExistsAsync(role)))
        {
           await roleManager.CreateAsync(new IdentityRole(role)); 
        }
    }

    //seed default user (admin)
    var defaultUser = new IdentityUser
    {
        Email = "loickmboutou@hotmail.fr",
        EmailConfirmed = false

    };

    if (userManager.Users.All(u => u.Id != defaultUser.Id))
    {
        var user = await userManager.FindByEmailAsync(defaultUser.Email);

        if (user == null)
        {
            await userManager.CreateAsync(defaultUser, "123Password#.");

            foreach (var role in roles)
            {
                await userManager.AddToRoleAsync(defaultUser, role);
            }
                
        }
        else
        {
            foreach (var role in roles)
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }

    }

}




app.UseRequestLocalization("en-US", "fr-FR");

app.Run();
