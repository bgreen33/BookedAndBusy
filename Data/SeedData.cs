using Microsoft.EntityFrameworkCore;

namespace BookedAndBusy.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new BookedAndBusyContext(
                serviceProvider.GetRequiredService<DbContextOptions<BookedAndBusyContext>>());
                
                context.Database.Migrate();
        }
    }
}
