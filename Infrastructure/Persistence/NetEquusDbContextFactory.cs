using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public class NetEquusDbContextFactory : IDesignTimeDbContextFactory<NetEquusDbContext>
    {
        public NetEquusDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<NetEquusDbContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=NetEquusDbTest;Encrypt = False; Integrated Security =True;TrustServerCertificate=True; Trusted_Connection = True");
            return new NetEquusDbContext(optionsBuilder.Options);
        }
    }
}
