using Microsoft.EntityFrameworkCore;
using MyMVCApp.DALEF.Context;

namespace MyMVCApp.DALEF.Context
{
    public static class DbContextFactory
    {
        public static AppDbContext Create(string connectionString)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new AppDbContext(options);
        }
    }
}
