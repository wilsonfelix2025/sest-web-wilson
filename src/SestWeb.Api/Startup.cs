using Autofac;
using Autofac.Configuration;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Linq;
using SestWeb.Api.Filters;
using SestWeb.Infra.MongoDataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspNetCore.Identity.Mongo;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json.Serialization;
using System.Text.Json;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.SpaServices.AngularCli;
using Microsoft.Extensions.Hosting;

namespace SestWeb.Api
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        private IWebHostEnvironment CurrentEnvironment { get; }

        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            CurrentEnvironment = env;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddIdentityMongoDbProvider<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireDigit = true;
                options.SignIn.RequireConfirmedEmail = false;
            }, mongoIdentityOptions =>
            {
                mongoIdentityOptions.ConnectionString = GetDbConnectionString();
            });

            services.AddResponseCompression();

            services.AddControllers(options =>
            {
                options.Filters.Add(typeof(ValidateModelAttribute));
            })
            .AddFluentValidation(fvc => fvc.RegisterValidatorsFromAssemblyContaining<Startup>())
<<<<<<< HEAD
            .AddJsonOptions(jsonOptions =>
            {
                jsonOptions.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                jsonOptions.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
=======
            //.AddJsonOptions(jsonOptions =>
            //{
            //    jsonOptions.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            //    jsonOptions.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

            //});
            .AddNewtonsoftJson(jsonOptions =>
            {
                jsonOptions.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
                jsonOptions.SerializerSettings.MissingMemberHandling = Newtonsoft.Json.MissingMemberHandling.Ignore;
                jsonOptions.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                jsonOptions.SerializerSettings.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());
>>>>>>> projeto-dotnet-8-v1
            });

            services.AddSpaStaticFiles(configuration =>
            {
                configuration.RootPath = "ClientApp/dist";
            });

            services.AddCors(options =>
            {
                options.AddPolicy("DevCorsPolicy", builder =>
                {
                    builder
                        .SetIsOriginAllowed(_ => true)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddCookie()
            .AddOAuth("Pocoweb", options =>
            {
                options.ClientId = Configuration.GetValue<string>("Pocoweb:ClientId");
                options.ClientSecret = Configuration.GetValue<string>("Pocoweb:ClientSecret");
                options.CallbackPath = new PathString(Configuration.GetValue<string>("Pocoweb:CallbackUrl"));

                options.AuthorizationEndpoint = Configuration.GetValue<string>("Pocoweb:AuthorizationEndpoint");
                options.TokenEndpoint = Configuration.GetValue<string>("Pocoweb:TokenEndpoint");
                options.UserInformationEndpoint = Configuration.GetValue<string>("Pocoweb:UserInformationEndpoint");

                options.Events = new OAuthEvents
                {
                    OnCreatingTicket = async context =>
                    {
                        var request = new HttpRequestMessage(HttpMethod.Get, context.Options.UserInformationEndpoint);
                        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", context.AccessToken);

                        var response = await context.Backchannel.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, context.HttpContext.RequestAborted);
                        response.EnsureSuccessStatusCode();

                        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                        context.RunClaimActions(document.RootElement);
                    }
                };
            });

            services.AddSwaggerGen(options =>
            {
                options.IncludeXmlComments(Path.ChangeExtension(typeof(Startup).Assembly.Location, "xml"));

                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Sest Web API",
                    Description = "API de execução de operações voltadas para estabilidade de poços"
                });

                options.CustomSchemaIds(x => x.FullName);
<<<<<<< HEAD
=======

>>>>>>> projeto-dotnet-8-v1

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Id = "Bearer",
                                Type = ReferenceType.SecurityScheme
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

<<<<<<< HEAD
            // ✅ Chamada para registrar os mapeamentos do MongoDB
            RegistrarMapeamentosMongo();
=======
            // Para o swagger suportar Newtonsoft.json
            services.AddSwaggerGenNewtonsoftSupport();
>>>>>>> projeto-dotnet-8-v1
        }



        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IServiceProvider services)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseSpaStaticFiles();

            app.UseRouting();

            app.UseCors("DevCorsPolicy");
            app.UseResponseCompression();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                var endpoint = env.IsProduction() ? "/gtep/swagger/v1/swagger.json" : "/swagger/v1/swagger.json";
                c.SwaggerEndpoint(endpoint, "API Versão 1.0");
            });

            app.UseSpa(spa =>
            {
                spa.Options.SourcePath = "ClientApp";

                if (env.IsDevelopment())
                {
                    spa.UseAngularCliServer(npmScript: "start");
                }
            });

            InitMainUser(services).GetAwaiter().GetResult();
        }

        public void ConfigureContainer(ContainerBuilder builder)
        {
            builder.RegisterModule(new ConfigurationModule(Configuration));
        }

        private async Task InitMainUser(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            var roleCheck = await roleManager.RoleExistsAsync(ApplicationRole.ADMIN_ROLE);
            if (!roleCheck)
            {
                await roleManager.CreateAsync(new ApplicationRole(ApplicationRole.ADMIN_ROLE));
            }

            var mainUser = new ApplicationUser
            {
                Email = "sestweb@puc-rio.br",
                UserName = "sestweb@puc-rio.br",
                PrimeiroNome = "Sest",
                SegundoNome = "Web",
                EmailConfirmed = true
            };

            await userManager.CreateAsync(mainUser, "Gtep@1234");
            var user = await userManager.FindByNameAsync(mainUser.UserName);
            await userManager.AddToRoleAsync(user, ApplicationRole.ADMIN_ROLE);
        }

        private string GetDbConnectionString()
        {
            var jsonString = File.ReadAllText($"autofac.{CurrentEnvironment.EnvironmentName}.json");
            var json = JObject.Parse(jsonString);

            var properties = json["modules"]
                .Where(x => x["properties"]?["ConnectionString"] != null && x["properties"]?["DatabaseName"] != null)
                .Select(t => t["properties"]).SingleOrDefault();

            if (properties == null)
            {
                throw new ArgumentException("Informações de conexão com banco de dados não fornecidas no arquivo autofac.");
            }

            var connectionString = properties["ConnectionString"].ToString();
            var databaseName = properties["DatabaseName"].ToString();

            return $"{connectionString}/{databaseName}";
        }

        // ✅ Novo método auxiliar para registrar mapeamentos
        private void RegistrarMapeamentosMongo()
        {
            SestWeb.Domain.Entities.Trajetoria.PontoDeTrajetória.Map();
            SestWeb.Domain.Entities.Trajetoria.PontosTrajetória.Map();
            SestWeb.Domain.Entities.Trajetoria.Trajetória.Map();
        }
    }
}
