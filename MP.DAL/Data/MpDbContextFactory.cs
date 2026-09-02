using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace MP.DAL.Data;

public class MpDbContextFactory : IDesignTimeDbContextFactory<MpDbContext>
{
    public MpDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MpDbContext>();

        var connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=MyPetsDb;Trusted_Connection=True;";

        optionsBuilder.UseSqlServer(connectionString);

        return new MpDbContext(optionsBuilder.Options);
    }
}
