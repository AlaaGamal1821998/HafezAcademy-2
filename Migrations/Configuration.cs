namespace lec2.Migrations
{
    using lec2.Models;
    using HafezAcademy.Migrations;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using HafezAcademy.Controllers;
  using akrmra.Controllers;
 
   

    internal sealed class Configuration : DbMigrationsConfiguration<lec2.Models.SchoolMvcLec2Contextt>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(lec2.Models.SchoolMvcLec2Contextt context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
            var roles = new List<Role>()
            {
                new Role(){Name = "Admin"},
                new Role() {Name = "User" }
            };

            foreach (var item in roles)
            {
                context.Roles.AddOrUpdate(r => r.Name, item);
            }
            context.SaveChanges();

            var user = new User
            {
                Name = "admin",
                Email = "admin@myapp.com",
                Password = "admin",
                RoleID = roles[0].Id
            };
            context.Users.AddOrUpdate(u => u.Name, user);

            var user2 = new User
            {
                Name = "Alaa",
                Email = "alaa@hafezacademy.com",
                Password = "al12345",
                RoleID = roles[1].Id
            };
            context.Users.AddOrUpdate(u => u.Name, user2);

            context.SaveChanges();
var user3 = new User
            {
                Name = "Amira",
                Email = "amira@hafezacademy.com",
                Password = "12345",
                RoleID = roles[1].Id
            };
            context.Users.AddOrUpdate(u => u.Name, user3);
   context.SaveChanges();
           

        }
    }
}
   