using Microsoft.EntityFrameworkCore.Design;

namespace AthleteHousing.Data;

public sealed class DataContextDesignFactory : IDesignTimeDbContextFactory<DataContext>
{
    public DataContext CreateDbContext(string[] args) =>
        new(Environment.GetEnvironmentVariable(DataContext.ConnectionStringVariable)
            ?? DataContext.DefaultConnectionString);
}
