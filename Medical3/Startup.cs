using Medical3.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Medical3.Startup))]
namespace Medical3
{
    public partial class Startup
    {
        private ApplicationDbContext db ;
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            db = new ApplicationDbContext();
            CreateDefaultRoleAndUser();
        }
        public void CreateDefaultRoleAndUser()
        {
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(db));
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
            IdentityRole role;
          
                   
            if(!roleManager.RoleExists("Admin")){
                role = new IdentityRole();
                role.Name = "Admin";
                roleManager.Create(role);

                var user = new ApplicationUser { Name = "admin", UserName = "admin2", Email = "admin2@admin.com", UserType = "Admin" };
               
              var check = userManager.Create(user, "Adminn12@");
           if (check.Succeeded) {
               IdentityRole role2 = roleManager.FindByName("Admin");
               userManager.AddToRole(user.Id, role2.Name);
                   
            }
            }

           
                if (!roleManager.RoleExists("Student"))
                {
                    role = new IdentityRole();
                    role.Name = "Student";
                    roleManager.Create(role);
                }
                if (!roleManager.RoleExists("Committee"))
                {
                    role = new IdentityRole();
                    role.Name = "Committee";
                    roleManager.Create(role);
                }
           
        }
    }
}
