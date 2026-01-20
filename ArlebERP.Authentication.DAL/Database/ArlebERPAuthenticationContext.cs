using ArlebERP.Authentication.DL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArlebERP.Authentication.DAL.Database
{
    public class ArlebERPAuthenticationContext: DbContext
    {
        public ArlebERPAuthenticationContext(DbContextOptions<ArlebERPAuthenticationContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ArlebERPAuthenticationContext).Assembly);
        }
    }
}
