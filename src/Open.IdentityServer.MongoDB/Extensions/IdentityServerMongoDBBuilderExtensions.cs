// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.


using Open.IdentityServer.MongoDB;
using Open.IdentityServer.MongoDB.Configuration;
using Open.IdentityServer.MongoDB.DbContexts;
using Open.IdentityServer.MongoDB.Entities;
using Open.IdentityServer.MongoDB.Interfaces;
using Open.IdentityServer.MongoDB.Options;
using Open.IdentityServer.MongoDB.Services;
using Open.IdentityServer.MongoDB.Stores;
using Open.IdentityServer.Services;
using Open.IdentityServer.Stores;
using Open.IdentityServer.Validation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using MongoDB.Bson.Serialization;
using System;
using System.Linq;

namespace Microsoft.Extensions.DependencyInjection
{
  public static class IdentityServerMongoDBBuilderExtensions
    {
        public static IIdentityServerBuilder AddConfigurationStore(
           this IIdentityServerBuilder builder, Action<MongoDBConfiguration> setupAction)
        {
            builder.Services.Configure(setupAction);

            return builder.AddConfigurationStore();
        }

        public static IIdentityServerBuilder AddConfigurationStore(
            this IIdentityServerBuilder builder, IConfiguration configuration)
        {
            builder.Services.Configure<MongoDBConfiguration>(configuration);

            return builder.AddConfigurationStore();
        }

        public static IIdentityServerBuilder AddOperationalStore(
           this IIdentityServerBuilder builder,
           Action<MongoDBConfiguration> setupAction,
           Action<TokenCleanupOptions> tokenCleanUpOptions = null)
        {
            builder.Services.Configure(setupAction);

            return builder.AddOperationalStore(tokenCleanUpOptions);
        }

        public static IIdentityServerBuilder AddOperationalStore(
            this IIdentityServerBuilder builder,
            IConfiguration configuration,
            Action<TokenCleanupOptions> tokenCleanUpOptions = null)
        {
            builder.Services.Configure<MongoDBConfiguration>(configuration);

            return builder.AddOperationalStore(tokenCleanUpOptions);
        }

        private static IIdentityServerBuilder AddConfigurationStore(
            this IIdentityServerBuilder builder)
        {
            ConfigureIgnoreExtraElementsConfigurationStore();

            builder.Services.AddScoped<IConfigurationDbContext, ConfigurationDbContext>();

            builder.Services.AddTransient<IClientStore, ClientStore>();
            builder.Services.AddTransient<IResourceStore, ResourceStore>();
            builder.Services.AddTransient<ICorsPolicyService, CorsPolicyService>();

            return builder;
        }

        private static IIdentityServerBuilder AddOperationalStore(
            this IIdentityServerBuilder builder,
            Action<TokenCleanupOptions> tokenCleanUpOptions = null)
        {
            ConfigureIgnoreExtraElementsOperationalStore();

            builder.Services.AddScoped<IPersistedGrantDbContext, PersistedGrantDbContext>();

            builder.Services.AddTransient<IPersistedGrantStore, PersistedGrantStore>();
            builder.Services.AddSingleUseGrants();

            var tco = new TokenCleanupOptions();
            tokenCleanUpOptions?.Invoke(tco);
            builder.Services.AddSingleton(tco);
            builder.Services.AddTransient<TokenCleanup>();
            builder.Services.AddSingleton<IHostedService, TokenCleanupService>();

            return builder;
        }

        private static void AddSingleUseGrants(this IServiceCollection services)
        {
            ServiceDescriptor codeStore = services.LastOrDefault(x => x.ServiceType == typeof(IAuthorizationCodeStore));

            // Leave an application's own store in place.
            if (codeStore?.ImplementationType == typeof(DefaultAuthorizationCodeStore))
            {
                services.Remove(codeStore);
                services.AddTransient<IAuthorizationCodeStore>(CreateAuthorizationCodeStore);
            }

            ServiceDescriptor validator = services.LastOrDefault(x => x.ServiceType == typeof(ITokenRequestValidator));

            if (validator != null)
            {
                services.Remove(validator);
                services.AddTransient<ITokenRequestValidator>(provider =>
                    ActivatorUtilities.CreateInstance<SingleUseTokenRequestValidator>(provider, CreateValidator(provider, validator)));
            }
        }

        private static DefaultAuthorizationCodeStore CreateAuthorizationCodeStore(IServiceProvider provider)
        {
            IPersistedGrantStore grants = provider.GetRequiredService<IPersistedGrantStore>();

            if (grants is PersistedGrantStore mongoGrants)
            {
                grants = new AuthorizationCodeGrantStore(mongoGrants);
            }

            return ActivatorUtilities.CreateInstance<DefaultAuthorizationCodeStore>(provider, grants);
        }

        private static ITokenRequestValidator CreateValidator(IServiceProvider provider, ServiceDescriptor descriptor)
        {
            return (ITokenRequestValidator)(descriptor.ImplementationInstance
                ?? descriptor.ImplementationFactory?.Invoke(provider)
                ?? ActivatorUtilities.CreateInstance(provider, descriptor.ImplementationType));
        }

        private static void ConfigureIgnoreExtraElementsConfigurationStore()
        {
            BsonClassMap.RegisterClassMap<Client>(cm =>
            {
                cm.AutoMap();
                cm.SetIgnoreExtraElements(true);
            });
            BsonClassMap.RegisterClassMap<IdentityResource>(cm =>
            {
                cm.AutoMap();
                cm.SetIgnoreExtraElements(true);
            });
            BsonClassMap.RegisterClassMap<ApiResource>(cm =>
            {
                cm.AutoMap();
                cm.SetIgnoreExtraElements(true);
            });
            BsonClassMap.RegisterClassMap<ApiScope>(cm =>
            {
              cm.AutoMap();
              cm.SetIgnoreExtraElements(true);
            });
        }

        private static void ConfigureIgnoreExtraElementsOperationalStore()
        {
            BsonClassMap.RegisterClassMap<PersistedGrant>(cm =>
            {
                cm.AutoMap();
                cm.SetIgnoreExtraElements(true);
            });
        }
    }
}