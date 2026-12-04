using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Ragkivio.Graphql.Endpoints.Documents;
using Ragkivio.Graphql.Options;
using Ragkivio.Graphql.Types;
using Scalar.AspNetCore;
using Scalar;
using Ragkivio.Graphql.Dataloaders.Document;

namespace Ragkivio.Graphql.Configuration.Presentation;

public static class PresentationConfiguration
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddPresentation()
        {
            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<AuthOption>>((options, auth) =>
                {
                    options.Authority = auth.Value.Authority;
                    options.Audience = auth.Value.Audience;
                });

            services.AddAuthentication(static options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(static options =>
            {
                options.MapInboundClaims = true;
            });

            services.AddCors(opts =>
            {
                opts.AddPolicy("AllowAllOrigin", policy =>
                {
                    policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
                });
            });

            services.AddGraphQLServer()
                .ModifyPagingOptions(opts =>
                {
                    opts.MaxPageSize = 100;
                    opts.IncludeTotalCount = true;
                    opts.DefaultPageSize = 25;
                })
                .TryAddTypeInterceptor<AggregateRootTypeInterceptor>()
                .AddAuthorization()
                .AddQueryType<QueryType>()
                .AddMutationType<MutationType>()
                .AddTypes()
                .AddFiltering()
                .AddSorting()
                .ModifyRequestOptions(opts =>
                {
                    opts.IncludeExceptionDetails = true;
                });

            services.AddHttpContextAccessor();
            services.AddHealthChecks();
            services.ApiRestConfig();
            return services;
        }

        private IServiceCollection ApiRestConfig()
        {
            services.AddOpenApi();
            services.AddScoped<UserProviderFilter>();
            return services;
        }
    }
}