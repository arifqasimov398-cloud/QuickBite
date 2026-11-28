namespace QuickBite.Api.Infrastructure.Configuration;

/// <summary>
/// Hosted startup service that runs <see cref="AdminSeeder"/> once the application starts.
/// Using <see cref="IHostedService"/> prevents EF Core design-time commands (such as creating migrations)
/// from attempting to connect to the database before migrations exist.
/// </summary>
public sealed class AdminSeederHostedService(IServiceScopeFactory scopeFactory) : IHostedService
{
    /// <inheritdoc />
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        AdminSeeder seeder = scope.ServiceProvider.GetRequiredService<AdminSeeder>();
        await seeder.SeedAsync(cancellationToken);

        DemoDataSeeder demoSeeder = scope.ServiceProvider.GetRequiredService<DemoDataSeeder>();
        await demoSeeder.SeedAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

/// <summary>
/// Registers QuickBite Phase 01 persistence, security, JWT authentication, role authorization,
/// ProblemDetails error handling, OpenAPI, and application services.
/// </summary>
public static class ServiceCollectionExtensions
{
    private const int MinimumJwtSecretUtf8Bytes = 32;

    /// <summary>
    /// Configures all QuickBite Phase 01 services and validates required configuration at startup.
    /// </summary>
    public static IServiceCollection AddQuickBiteServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        AddValidatedOptions(services, configuration);
        AddPersistence(services, configuration);
        AddSecurityAndAuthentication(services, configuration);
        AddCorsPolicy(services, configuration);
        AddRateLimiting(services, configuration);
        AddApplicationServices(services);
        AddErrorHandling(services);
        AddApiDocumentation(services);

        return services;
    }

    private static void AddCorsPolicy(IServiceCollection services, IConfiguration configuration)
    {
        ApiSecuritySettings securitySettings = configuration
            .GetSection(ApiSecuritySettings.SectionName)
            .Get<ApiSecuritySettings>() ?? new ApiSecuritySettings();

        string[] allowedOrigins = securitySettings.AllowedCorsOrigins
            .Where(origin => !string.IsNullOrWhiteSpace(origin) && !string.Equals(origin.Trim(), "*", StringComparison.Ordinal))
            .Select(origin => origin.Trim().TrimEnd('/'))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        services.AddCors(options =>
        {
            options.AddPolicy("QuickBiteFrontend", policy =>
            {
                if (allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .WithExposedHeaders("Retry-After");
                }
            });
        });
    }

    private static void AddValidatedOptions(IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString) || IsPlaceholder(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is missing or still contains a placeholder. " +
                "Configure a real SQL Server connection string via User Secrets, appsettings.Local.json, or environment variables.");
        }

        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.SectionName))
            .ValidateDataAnnotations()
            .Validate(
                settings => !IsPlaceholder(settings.SecretKey)
                    && Encoding.UTF8.GetByteCount(settings.SecretKey) >= MinimumJwtSecretUtf8Bytes,
                $"JwtSettings:SecretKey must be a non-placeholder value of at least {MinimumJwtSecretUtf8Bytes} UTF-8 bytes (256 bits).")
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.Issuer) && !string.IsNullOrWhiteSpace(settings.Audience),
                "JwtSettings:Issuer and JwtSettings:Audience must be configured.")
            .ValidateOnStart();

        services.AddOptions<AdminSeedSettings>()
            .Bind(configuration.GetSection(AdminSeedSettings.SectionName))
            .ValidateDataAnnotations()
            .Validate(
                settings => !IsPlaceholder(settings.Password)
                    && Encoding.UTF8.GetByteCount(settings.Password) <= IPasswordHasher.MaxPasswordUtf8Bytes,
                $"AdminSeedSettings:Password must be configured via secrets and must not exceed {IPasswordHasher.MaxPasswordUtf8Bytes} UTF-8 bytes.")
            .ValidateOnStart();

        services.AddOptions<PasswordHashingSettings>()
            .Bind(configuration.GetSection(PasswordHashingSettings.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<RateLimitingSettings>()
            .Bind(configuration.GetSection(RateLimitingSettings.SectionName))
            .ValidateDataAnnotations()
            .Validate(
                settings => settings.Login is not null
                    && settings.Register is not null
                    && settings.Login.PermitLimit >= 1 && settings.Login.WindowSeconds >= 1
                    && settings.Register.PermitLimit >= 1 && settings.Register.WindowSeconds >= 1,
                "RateLimitingSettings Login and Register policies must define positive PermitLimit and WindowSeconds.")
            .ValidateOnStart();

        services.AddOptions<ApiSecuritySettings>()
            .Bind(configuration.GetSection(ApiSecuritySettings.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<DemoDataSeedSettings>()
            .Bind(configuration.GetSection(DemoDataSeedSettings.SectionName))
            .ValidateOnStart();
    }

    private static void AddPersistence(IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection")!;

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IIngredientRepository, IngredientRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductIngredientRepository, ProductIngredientRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();
    }

    private static void AddSecurityAndAuthentication(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        JwtSettings jwtSettings = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
            ?? new JwtSettings();

        // Guard against missing/placeholder keys even before the options validator runs on host start.
        if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey)
            || IsPlaceholder(jwtSettings.SecretKey)
            || Encoding.UTF8.GetByteCount(jwtSettings.SecretKey) < MinimumJwtSecretUtf8Bytes)
        {
            throw new InvalidOperationException(
                $"JwtSettings:SecretKey is missing, a placeholder, or shorter than {MinimumJwtSecretUtf8Bytes} UTF-8 bytes. " +
                "Supply a strong key via .NET User Secrets, appsettings.Local.json, or environment variables.");
        }

        byte[] signingKeyBytes = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                // Keep standard JWT claim names (such as 'sub' and 'email') predictable without legacy WS-Fed remapping.
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    RequireSignedTokens = true,
                    RequireExpirationTime = true,
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(signingKeyBytes),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    // Zero clock skew ensures expired tokens are rejected immediately at their exact exp timestamp.
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = JwtRegisteredClaimNames.Sub,
                    RoleClaimType = ClaimTypes.Role
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                        IProblemDetailsService problemDetailsService = context.HttpContext.RequestServices
                            .GetRequiredService<IProblemDetailsService>();

                        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                        {
                            HttpContext = context.HttpContext,
                            ProblemDetails = new ProblemDetails
                            {
                                Status = StatusCodes.Status401Unauthorized,
                                Title = "Unauthorized",
                                Detail = "Authentication is required or the provided bearer token is invalid or expired.",
                                Instance = context.HttpContext.Request.Path
                            }
                        });
                    },
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;

                        IProblemDetailsService problemDetailsService = context.HttpContext.RequestServices
                            .GetRequiredService<IProblemDetailsService>();

                        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                        {
                            HttpContext = context.HttpContext,
                            ProblemDetails = new ProblemDetails
                            {
                                Status = StatusCodes.Status403Forbidden,
                                Title = "Forbidden",
                                Detail = "You do not have sufficient role permissions to access this resource.",
                                Instance = context.HttpContext.Request.Path
                            }
                        });
                    }
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(nameof(UserRole.Customer), policy => policy.RequireRole(nameof(UserRole.Customer)))
            .AddPolicy(nameof(UserRole.Admin), policy => policy.RequireRole(nameof(UserRole.Admin)));
    }

    private static void AddRateLimiting(IServiceCollection services, IConfiguration configuration)
    {
        RateLimitingSettings settings = configuration
            .GetSection(RateLimitingSettings.SectionName)
            .Get<RateLimitingSettings>() ?? new RateLimitingSettings();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Partition strictly by TCP remote IP address; never trust unverified X-Forwarded-For client headers.
            options.AddPolicy(RateLimitingPolicies.Login, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = settings.Login.PermitLimit,
                        Window = TimeSpan.FromSeconds(settings.Login.WindowSeconds),
                        QueueLimit = settings.Login.QueueLimit,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        AutoReplenishment = true
                    }));

            options.AddPolicy(RateLimitingPolicies.Register, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = settings.Register.PermitLimit,
                        Window = TimeSpan.FromSeconds(settings.Register.WindowSeconds),
                        QueueLimit = settings.Register.QueueLimit,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        AutoReplenishment = true
                    }));

            options.OnRejected = async (rejectedContext, cancellationToken) =>
            {
                HttpContext httpContext = rejectedContext.HttpContext;
                httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

                int retryAfterSeconds = rejectedContext.Lease.TryGetMetadata(
                    MetadataName.RetryAfter,
                    out TimeSpan retryAfter)
                    ? Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds))
                    : Math.Max(1, settings.Login.WindowSeconds);

                httpContext.Response.Headers.RetryAfter = retryAfterSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture);

                ILogger logger = httpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("QuickBite.Api.RateLimiting");
                logger.LogWarning(
                    "Rate limit exceeded for {Method} {Path}. Retry after {RetryAfterSeconds}s.",
                    httpContext.Request.Method,
                    httpContext.Request.Path,
                    retryAfterSeconds);

                IProblemDetailsService problemDetailsService = httpContext.RequestServices
                    .GetRequiredService<IProblemDetailsService>();

                await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = "Too Many Requests",
                        Detail = $"Too many requests. Please try again after {retryAfterSeconds} seconds.",
                        Instance = httpContext.Request.Path
                    }
                });
            };
        });
    }

    private static void AddApplicationServices(IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IIngredientService, IngredientService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductIngredientService, ProductIngredientService>();
        services.AddScoped<IProductCustomizationService, ProductCustomizationService>();
        services.AddSingleton<IOrderPricingService, OrderPricingService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderStatusService, OrderStatusService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<AdminSeeder>();
        services.AddScoped<DemoDataSeeder>();
        services.AddHostedService<AdminSeederHostedService>();
    }

    private static void AddErrorHandling(IServiceCollection services)
    {
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
            };
        });
        services.AddExceptionHandler<GlobalExceptionHandler>();
    }

    private static void AddApiDocumentation(IServiceCollection services)
    {
        services.AddTransient<OpenApiBearerSecuritySchemeTransformer>();
        services.AddTransient<OpenApiOperationAuthorizationTransformer>();

        services.AddOpenApi("v1", options =>
        {
            options.AddDocumentTransformer<OpenApiBearerSecuritySchemeTransformer>();
            options.AddOperationTransformer<OpenApiOperationAuthorizationTransformer>();
        });
    }

    private static bool IsPlaceholder(string value)
    {
        return value.Contains("REPLACE_", StringComparison.OrdinalIgnoreCase);
    }
}
