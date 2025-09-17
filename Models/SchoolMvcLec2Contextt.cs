using lec2.Migrations;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using akrmra.Models;

namespace lec2.Models
{
    public class SchoolMvcLec2Contextt : DbContext
    {
        public DbSet<akrmra.Models.Discount> Discounts { get; set; } 
      
        public DbSet<Afterbuy>Afterbuys  { get; set; }
      
        public DbSet<Comment>Comments  { get; set; }
       
        public DbSet<User> Users { get; set; }
      
        public DbSet<Data2> Datas2 { get; set; }
       
        public DbSet<Role> Roles { get; set; }
       
        public DbSet<model1> model1s { get; set; }
        public DbSet<Iqrar> IqrarS { get; set; }
        public DbSet<Ishtrak> IshtrakS { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            //fluent API
            modelBuilder.Entity<Afterbuy>().Property(a => a.AfterbuyName).IsRequired()
                .HasMaxLength(150);
         
        }

        
    }
}