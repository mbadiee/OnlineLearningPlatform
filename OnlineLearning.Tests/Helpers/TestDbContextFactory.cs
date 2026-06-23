using Microsoft.EntityFrameworkCore;
using OnlineLearning.Infrastructure.Data;

namespace OnlineLearning.Tests.Helpers;

// هر تست باید یک دیتابیس ایزوله داشته باشد
// با Guid نام منحصربه‌فرد می‌سازیم تا تست‌ها روی هم تأثیر نگذارند
public static class TestDbContextFactory
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}
