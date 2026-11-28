namespace QuickBite.Api.Infrastructure.Configuration;

/// <summary>
/// Enriches the generated .NET 10 OpenAPI document with metadata and the JWT Bearer security scheme definition
/// so developers can authorize and test protected endpoints directly in Scalar (<c>/scalar/v1</c>).
/// </summary>
public sealed class OpenApiBearerSecuritySchemeTransformer(
    IAuthenticationSchemeProvider authenticationSchemeProvider) : IOpenApiDocumentTransformer
{
    internal const string BearerSchemeName = JwtBearerDefaults.AuthenticationScheme;

    /// <inheritdoc />
    public async Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Info.Title = "QuickBite Fast Food Ordering API";
        document.Info.Version = "v1";
        document.Info.Description =
            "QuickBite REST API providing JWT Bearer authentication with rate limiting on login/register, " +
            "public active menu discovery, Customer product customization/pricing preview/order management, " +
            "and Admin menu management, order status workflow, filtering/pagination, and read-only sales analytics.";

        IEnumerable<AuthenticationScheme> schemes = await authenticationSchemeProvider.GetAllSchemesAsync();
        if (!schemes.Any(scheme => string.Equals(scheme.Name, BearerSchemeName, StringComparison.Ordinal)))
        {
            return;
        }

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes[BearerSchemeName] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Paste a valid JWT access token obtained from POST /api/auth/login."
        };
    }
}

/// <summary>
/// Applies the JWT Bearer security requirement selectively to OpenAPI operations protected by <see cref="AuthorizeAttribute"/>
/// while keeping anonymous public endpoints clearly marked as unauthenticated in Scalar.
/// </summary>
public sealed class OpenApiOperationAuthorizationTransformer : IOpenApiOperationTransformer
{
    /// <inheritdoc />
    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        IList<object> metadata = context.Description.ActionDescriptor.EndpointMetadata;
        bool hasAllowAnonymous = metadata.OfType<IAllowAnonymous>().Any();
        bool hasAuthorize = metadata.OfType<IAuthorizeData>().Any();

        if (!hasAuthorize || hasAllowAnonymous)
        {
            return Task.CompletedTask;
        }

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(OpenApiBearerSecuritySchemeTransformer.BearerSchemeName, context.Document)] = []
        });

        return Task.CompletedTask;
    }
}
