```cs
DbContextOptions<ApplicationDbContext>? options = new DbContextOptionsBuilder<ApplicationDbContext>().Options;
DbContextMock<ApplicationDbContext> dbContextMock = new(options);
ApplicationDbContext applicationDbContext = dbContextMock.Object;
```
