using juan.Models;
using Microsoft.EntityFrameworkCore;

namespace juan.Data.SeedData
{
    public static class SubscriberSeedData
    {
        public static void Seed(ModelBuilder builder)
        {
            builder.Entity<Subscriber>().HasData(
                new Subscriber
                {
                    Id = 1,
                    Email = "subscriber@juan.com",
                    IsActive = true,
                    SubscribedDate = new DateTime(2026, 1, 1)
                }
            );
        }
    }
}
