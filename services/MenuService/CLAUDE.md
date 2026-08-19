# MenuService — CLAUDE.md

## Overview

MenuService là microservice quản lý danh mục dịch vụ (menu) cho hệ thống tiệm nail/spa.  
Thuộc hệ thống SpaSystem tại `d:/Justice/Personal/SpaSystem/services/`.

**Trách nhiệm:** Quản lý Category (nhóm dịch vụ), MenuItem (dịch vụ cụ thể), giá, thời gian thực hiện, trạng thái hoạt động.

---

## Solution Structure

```
MenuService/
├── Menu.API/                  # Presentation layer — Controllers, Middlewares, Program.cs
├── Menu.Application/          # Use-cases — CQRS Handlers, DTOs, Interfaces, Validators
├── Menu.Domain/               # Enterprise logic — Entities, Value Objects, Domain Events
├── Menu.Infrastructure/       # Technical concerns — EF Core, Dapper, Redis, JWT validation
└── MenuService.slnx
```

---

## Architecture: Clean Architecture

Dependency direction: `API → Application → Domain`. Infrastructure implements Application interfaces.

| Layer | Project | Trách nhiệm |
|---|---|---|
| Domain | `Menu.Domain` | Entity, Value Object, Domain Event, không phụ thuộc bất kỳ layer nào |
| Application | `Menu.Application` | Command/Query handlers, port interfaces, DTOs, business rules |
| Infrastructure | `Menu.Infrastructure` | EF Core DbContext, Dapper queries, Redis, Repositories |
| API | `Menu.API` | Controllers, Middleware, DI wiring, Program.cs |

**Nguyên tắc bất biến:**
- Domain không được import bất kỳ NuGet package nào ngoài `MediatR.Contracts` (cho domain events).
- Application chỉ được phép định nghĩa interface, không import EF Core hay Dapper.
- Infrastructure implements interface từ Application, không được reference lên API.

---

## CQRS + MediatR

Mọi use-case đều đi qua MediatR. Không gọi repository trực tiếp từ Controller.

### Command (write) — dùng EF Core

```csharp
// Menu.Application/Features/MenuItems/Commands/CreateMenuItem/
public record CreateMenuItemCommand(string Name, Guid CategoryId, decimal Price, int DurationMinutes)
    : IRequest<Result<Guid>>;

public class CreateMenuItemCommandHandler : IRequestHandler<CreateMenuItemCommand, Result<Guid>>
{
    private readonly IMenuItemRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateMenuItemCommandHandler(IMenuItemRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateMenuItemCommand request, CancellationToken ct)
    {
        var item = MenuItem.Create(request.Name, request.CategoryId, request.Price, request.DurationMinutes);
        await _repository.AddAsync(item, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result<Guid>.Success(item.Id);
    }
}
```

### Query (read) — dùng Dapper + Redis cache

```csharp
// Menu.Application/Features/MenuItems/Queries/GetMenuItems/
public record GetMenuItemsByCategoryQuery(Guid CategoryId) : IRequest<List<MenuItemDto>>;

public class GetMenuItemsByCategoryQueryHandler
    : IRequestHandler<GetMenuItemsByCategoryQuery, List<MenuItemDto>>
{
    private readonly IMenuItemQuery _query;

    public GetMenuItemsByCategoryQueryHandler(IMenuItemQuery query) => _query = query;

    public Task<List<MenuItemDto>> Handle(GetMenuItemsByCategoryQuery request, CancellationToken ct)
        => _query.GetByCategoryAsync(request.CategoryId, ct);
}
```

### Folder convention

```
Features/
  {Aggregate}/
    Commands/
      {ActionName}/
        {ActionName}Command.cs
        {ActionName}CommandHandler.cs
        {ActionName}CommandValidator.cs   # FluentValidation (nếu cần)
    Queries/
      {QueryName}/
        {QueryName}Query.cs
        {QueryName}QueryHandler.cs
    DTOs/
      {Aggregate}Dto.cs
```

---

## Domain Layer

### Entity base

```csharp
// Menu.Domain/Common/Entity.cs
public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    protected void RaiseDomainEvent(IDomainEvent e) => _domainEvents.Add(e);
    public void ClearDomainEvents() => _domainEvents.Clear();
}
```

### Core entities của Menu domain

- **Category** — nhóm dịch vụ (Nails, Hair, Facial, …)
- **MenuItem** — dịch vụ cụ thể, thuộc một Category
  - Properties: `Name`, `Description`, `Price` (Value Object), `DurationMinutes`, `IsActive`, `ImageUrl`
- **Price** — Value Object (không phải Entity)

Tất cả constructor `public` bị blocked; dùng factory method `Create(...)` để enforce invariants.

---

## Data Access

### EF Core — chỉ dùng cho Commands

```csharp
// Menu.Infrastructure/Persistence/MenuDbContext.cs
public class MenuDbContext : DbContext
{
    public MenuDbContext(DbContextOptions<MenuDbContext> options) : base(options) { }
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MenuDbContext).Assembly);
    }
}
```

- Mỗi entity có file Configuration riêng: `Menu.Infrastructure/Persistence/Configurations/MenuItemConfiguration.cs`
- Dùng `IEntityTypeConfiguration<T>` thay vì config trong OnModelCreating.

### Dapper — chỉ dùng cho Queries

```csharp
// Menu.Application/Common/Interfaces/Queries/IMenuItemQuery.cs
public interface IMenuItemQuery
{
    Task<List<MenuItemDto>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default);
    Task<MenuItemDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<MenuItemDto>> GetActiveItemsAsync(CancellationToken ct = default);
}

// Menu.Infrastructure/Queries/MenuItemQuery.cs
public class MenuItemQuery : IMenuItemQuery
{
    private readonly IDbConnection _db;

    public MenuItemQuery(IDbConnection db) => _db = db;

    public async Task<List<MenuItemDto>> GetByCategoryAsync(Guid categoryId, CancellationToken ct)
    {
        const string sql = """
            SELECT mi.Id, mi.Name, mi.Price, mi.DurationMinutes, mi.IsActive
            FROM MenuItems mi
            WHERE mi.CategoryId = @CategoryId AND mi.IsActive = 1
            ORDER BY mi.Name
            """;

        var result = await _db.QueryAsync<MenuItemDto>(sql, new { CategoryId = categoryId });
        return result.AsList();
    }
}
```

- Dapper connection đăng ký dạng `IDbConnection` (Scoped) trong DI.
- Không dùng EF Core DbContext trong Query handlers.

---

## Redis Cache

Cache áp dụng cho các query đọc nhiều (danh sách MenuItem, Category).  
Implement qua decorator pattern hoặc trực tiếp trong Query class.

```csharp
// Menu.Infrastructure/Queries/CachedMenuItemQuery.cs
public class CachedMenuItemQuery : IMenuItemQuery
{
    private readonly IMenuItemQuery _inner;
    private readonly IDistributedCache _cache;
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(30);

    public CachedMenuItemQuery(IMenuItemQuery inner, IDistributedCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<List<MenuItemDto>> GetByCategoryAsync(Guid categoryId, CancellationToken ct)
    {
        var key = $"menu:category:{categoryId}:items";
        var cached = await _cache.GetStringAsync(key, ct);
        if (cached is not null)
            return JsonSerializer.Deserialize<List<MenuItemDto>>(cached)!;

        var data = await _inner.GetByCategoryAsync(categoryId, ct);
        await _cache.SetStringAsync(key, JsonSerializer.Serialize(data),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = DefaultTtl }, ct);
        return data;
    }
}
```

**Cache key convention:** `menu:{entity}:{id}:{scope}`  
**Invalidation:** xóa cache trong Command handler sau khi SaveChanges thành công.

---

## JWT Authentication (HS256)

MenuService **không phát JWT** — chỉ xác thực token được phát bởi AuthService.

```csharp
// Menu.API/Program.cs — JWT validation setup
var jwtSection = builder.Configuration.GetSection("Jwt");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = true;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtSection["Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSection["Secret"]!)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization();
```

**appsettings.json:**
```json
"Jwt": {
  "Secret": "{{same-secret-as-AuthService}}",
  "Issuer": "SpaSystem.Auth",
  "Audience": "SpaSystem.Menu"
}
```

Controllers dùng `[Authorize]` attribute. Public endpoints (xem menu) có thể `[AllowAnonymous]`.

---

## Dependency Injection

Mỗi layer có static extension method riêng. Không đăng ký service trực tiếp trong Program.cs.

```csharp
// Menu.Application/DependencyInjection/DependencyInjection.cs
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly); // FluentValidation
        return services;
    }
}

// Menu.Infrastructure/DependencyInjection/DependencyInjection.cs
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        // EF Core
        services.AddDbContext<MenuDbContext>(opt =>
            opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Dapper
        services.AddScoped<IDbConnection>(_ =>
            new SqlConnection(configuration.GetConnectionString("DefaultConnection")));

        // Repositories (Command)
        services.AddScoped<IMenuItemRepository, MenuItemRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Queries (Read — Dapper)
        services.AddScoped<IMenuItemQuery, MenuItemQuery>();
        services.AddScoped<ICategoryQuery, CategoryQuery>();

        // Redis Cache — decorator cho Query
        services.Decorate<IMenuItemQuery, CachedMenuItemQuery>();
        services.Decorate<ICategoryQuery, CachedCategoryQuery>();

        // Redis
        services.AddStackExchangeRedisCache(opt =>
        {
            opt.Configuration = configuration.GetConnectionString("Redis");
            opt.InstanceName = "MenuApi:";
        });

        return services;
    }
}
```

```csharp
// Menu.API/Program.cs
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
```

---

## API Controllers

```csharp
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Authorize]
public class MenuItemsController : ControllerBase
{
    private readonly ISender _sender;
    public MenuItemsController(ISender sender) => _sender = sender;

    [HttpGet("{categoryId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByCategory(Guid categoryId, CancellationToken ct)
    {
        var result = await _sender.Send(new GetMenuItemsByCategoryQuery(categoryId), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMenuItemRequest request, CancellationToken ct)
    {
        var result = await _sender.Send(new CreateMenuItemCommand(
            request.Name, request.CategoryId, request.Price, request.DurationMinutes), ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetByCategory), new { categoryId = request.CategoryId }, result.Value)
            : BadRequest(result.Error);
    }
}
```

- Inject `ISender` (MediatR), không inject Handler trực tiếp.
- Controller chỉ map request → command/query → trả response; không chứa business logic.
- Dùng `[ApiVersion]` — xem API Versioning section.

---

## Result Pattern

Dùng `Result<T>` cho Command responses. Query handlers trả thẳng DTO.

```csharp
// Menu.Application/Common/Result.cs
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public Error? Error { get; }

    private Result(bool isSuccess, T? value, Error? error)
    {
        IsSuccess = isSuccess; Value = value; Error = error;
    }

    public static Result<T> Success(T value) => new(true, value, null);
    public static Result<T> Failure(Error error) => new(false, default, error);
}

// Menu.Application/Common/Error.cs
public record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NotFound = new("NotFound", "Resource not found.");
}
```

---

## Error Handling

Global exception middleware đặt trong `Menu.API/Middlewares/ExceptionMiddleware.cs`.  
Trả về `ProblemDetails` (RFC 7807).

```csharp
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next; _logger = logger;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
            ctx.Response.ContentType = "application/problem+json";
            await ctx.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = 500,
                Title = "Internal Server Error",
                Detail = ex.Message
            });
        }
    }
}
```

---

## Logging

Dùng **Serilog** (giống BookingService):

```csharp
// Program.cs
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.Seq("http://localhost:5342")
    .CreateLogger();

builder.Host.UseSerilog();
```

---

## API Versioning

Dùng `Asp.Versioning` (giống BookingService). Default version: `1.0`.

```csharp
builder.Services.AddApiVersioning(opt =>
{
    opt.DefaultApiVersion = new ApiVersion(1, 0);
    opt.AssumeDefaultVersionWhenUnspecified = true;
    opt.ReportApiVersions = true;
})
.AddApiExplorer(opt =>
{
    opt.GroupNameFormat = "'v'VVV";
    opt.SubstituteApiVersionInUrl = true;
});
```

---

## NuGet Packages (dự kiến)

| Package | Layer | Mục đích |
|---|---|---|
| `MediatR` | Application | CQRS dispatcher |
| `FluentValidation.DependencyInjectionExtensions` | Application | Command validation |
| `Microsoft.EntityFrameworkCore.SqlServer` | Infrastructure | EF Core + SQL Server |
| `Dapper` | Infrastructure | Query |
| `Scrutor` | Infrastructure | Decorator pattern (Decorate) |
| `StackExchange.Redis` | Infrastructure | Redis connection |
| `Microsoft.Extensions.Caching.StackExchangeRedis` | Infrastructure | IDistributedCache |
| `Serilog.AspNetCore` | API | Logging |
| `Serilog.Sinks.Seq` | API | Log sink |
| `Asp.Versioning.Mvc` | API | API versioning |
| `Asp.Versioning.Mvc.ApiExplorer` | API | Swagger versioning |

---

## Conventions

- **Namespace:** `MenuSystem.{Layer}.{...}` (e.g. `MenuSystem.Application.Features.MenuItems.Commands`)
- **File per class** — không gộp nhiều class trong 1 file
- **Record** cho Command/Query (immutable)
- **Async/await** mọi I/O — không dùng `.Result` hay `.Wait()`
- **CancellationToken** phải truyền xuống đến tận DbContext và SQL calls
- Không trả `null` từ Query handler — trả empty list hoặc `null` nếu single item not found (caller kiểm tra)
- Không đặt business logic trong Controller hay Infrastructure

---

## Unit Testing

**Quy tắc bắt buộc:** Mỗi khi thêm tính năng mới hoặc chỉnh sửa tính năng cũ, phải viết/cập nhật unit test tương ứng trước khi coi task là hoàn thành.

### Test project structure

```
MenuService/
└── Menu.Tests/
    ├── Unit/
    │   ├── Domain/                  # Test entity, value object, domain logic
    │   ├── Application/
    │   │   ├── Commands/            # Test command handlers
    │   │   └── Queries/             # Test query handlers
    │   └── Infrastructure/
    │       └── Cache/               # Test cached decorator
    └── Menu.Tests.csproj
```

### NuGet packages cho test

| Package | Mục đích |
|---|---|
| `xunit` | Test runner |
| `xunit.runner.visualstudio` | Run trong VS |
| `Moq` | Mock dependencies |
| `FluentAssertions` | Assertion dễ đọc |
| `Microsoft.EntityFrameworkCore.InMemory` | In-memory DbContext (nếu cần) |

### Nguyên tắc

- **Không mock Domain** — test Domain trực tiếp, không có dependency nào cần mock.
- **Mock tất cả dependencies ở Application layer** — repository, unit of work, query interface đều được mock bằng `Moq`.
- **Không test Controller** — business logic không nằm ở đó; test handler là đủ.
- **Một test, một assertion logic** — nếu cần assert nhiều thứ về cùng một kết quả thì dùng FluentAssertions để gom lại.
- **Tên test:** `{Method}_{Scenario}_{ExpectedResult}` — ví dụ `Handle_WhenCategoryNotFound_ReturnsFailure`.

### Test Command Handler

```csharp
// Menu.Tests/Unit/Application/Commands/CreateMenuItemCommandHandlerTests.cs
public class CreateMenuItemCommandHandlerTests
{
    private readonly Mock<IMenuItemRepository> _repositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly CreateMenuItemCommandHandler _handler;

    public CreateMenuItemCommandHandlerTests()
    {
        _handler = new CreateMenuItemCommandHandler(
            _repositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ReturnsSuccessWithNewId()
    {
        var command = new CreateMenuItemCommand("Sơn gel", Guid.NewGuid(), 150_000m, 60);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<MenuItem>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenRepositoryThrows_PropagatesException()
    {
        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<MenuItem>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("DB error"));

        var act = () => _handler.Handle(
            new CreateMenuItemCommand("X", Guid.NewGuid(), 100m, 30), CancellationToken.None);

        await act.Should().ThrowAsync<Exception>().WithMessage("DB error");
    }
}
```

### Test Query Handler

```csharp
// Menu.Tests/Unit/Application/Queries/GetMenuItemsByCategoryQueryHandlerTests.cs
public class GetMenuItemsByCategoryQueryHandlerTests
{
    private readonly Mock<IMenuItemQuery> _queryMock = new();
    private readonly GetMenuItemsByCategoryQueryHandler _handler;

    public GetMenuItemsByCategoryQueryHandlerTests()
    {
        _handler = new GetMenuItemsByCategoryQueryHandler(_queryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCategoryId_ReturnsDtoList()
    {
        var categoryId = Guid.NewGuid();
        var expected = new List<MenuItemDto>
        {
            new(Guid.NewGuid(), "Sơn gel", 150_000m, 60, true)
        };
        _queryMock
            .Setup(q => q.GetByCategoryAsync(categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var result = await _handler.Handle(
            new GetMenuItemsByCategoryQuery(categoryId), CancellationToken.None);

        result.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Handle_WhenCategoryHasNoItems_ReturnsEmptyList()
    {
        _queryMock
            .Setup(q => q.GetByCategoryAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<MenuItemDto>());

        var result = await _handler.Handle(
            new GetMenuItemsByCategoryQuery(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeEmpty();
    }
}
```

### Test Domain Entity

```csharp
// Menu.Tests/Unit/Domain/MenuItemTests.cs
public class MenuItemTests
{
    [Fact]
    public void Create_WithValidData_ReturnsActiveMenuItem()
    {
        var item = MenuItem.Create("Sơn gel", Guid.NewGuid(), 150_000m, 60);

        item.Name.Should().Be("Sơn gel");
        item.IsActive.Should().BeTrue();
        item.Id.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithEmptyName_ThrowsDomainException(string? name)
    {
        var act = () => MenuItem.Create(name!, Guid.NewGuid(), 150_000m, 60);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithNegativePrice_ThrowsDomainException()
    {
        var act = () => MenuItem.Create("Sơn gel", Guid.NewGuid(), -1m, 60);

        act.Should().Throw<DomainException>();
    }
}
```

### Test Cache Decorator

```csharp
// Menu.Tests/Unit/Infrastructure/Cache/CachedMenuItemQueryTests.cs
public class CachedMenuItemQueryTests
{
    private readonly Mock<IMenuItemQuery> _innerMock = new();
    private readonly Mock<IDistributedCache> _cacheMock = new();
    private readonly CachedMenuItemQuery _sut;

    public CachedMenuItemQueryTests()
    {
        _sut = new CachedMenuItemQuery(_innerMock.Object, _cacheMock.Object);
    }

    [Fact]
    public async Task GetByCategoryAsync_WhenCacheHit_DoesNotCallInner()
    {
        var categoryId = Guid.NewGuid();
        var cached = JsonSerializer.SerializeToUtf8Bytes(new List<MenuItemDto>());
        _cacheMock
            .Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(cached);

        await _sut.GetByCategoryAsync(categoryId, CancellationToken.None);

        _innerMock.Verify(q => q.GetByCategoryAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetByCategoryAsync_WhenCacheMiss_CallsInnerAndSetsCache()
    {
        _cacheMock
            .Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);
        _innerMock
            .Setup(q => q.GetByCategoryAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<MenuItemDto>());

        await _sut.GetByCategoryAsync(Guid.NewGuid(), CancellationToken.None);

        _innerMock.Verify(q => q.GetByCategoryAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);
        _cacheMock.Verify(c => c.SetAsync(It.IsAny<string>(), It.IsAny<byte[]>(),
            It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
```

### Checklist khi hoàn thành một tính năng

- [ ] Command handler có test: happy path + failure case
- [ ] Query handler có test: có data + empty
- [ ] Domain entity/value object có test: valid input + invalid input (boundary)
- [ ] Nếu có cached decorator mới: test cache hit và cache miss
- [ ] Tất cả test phải pass (`dotnet test`) trước khi commit

---

## Related Services

| Service | Path | Vai trò |
|---|---|---|
| AuthService | `../Auth/` | Phát JWT; MenuService chỉ validate |
| BookingService | `../BookingService/` | Tham chiếu MenuItem khi tạo booking |
