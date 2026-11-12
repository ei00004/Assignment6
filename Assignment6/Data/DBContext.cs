using System;
using System.Collections.Generic;
using System.Text;
using Assignment6.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment6.Data
{
    public class DBContext : DbContext
    {
        public DbSet<Person> People { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=people.db");
        }
    }
}
