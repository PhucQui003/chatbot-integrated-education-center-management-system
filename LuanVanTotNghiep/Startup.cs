using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.Data.Interfaces.IUnitOfWork;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.Services;
using LuanVanTotNghiep.Data.UnitOfWork;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpClient();
            services.AddControllersWithViews();
            services.AddAuthentication(auth =>
            {
                auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = AppConstant.ISSUER,
                    ValidAudience = AppConstant.ISSUER,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(AppConstant.PRIVATE_KEY))
                };
                opt.SaveToken = true;
            });
            services.AddMvc().AddCookieTempDataProvider();

            #region DI UnitOfWork
            services.AddTransient<IUnitOfWork, UnitOfWork>();
            #endregion

            #region DI Service
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<ICenterService, CenterService>();
            services.AddTransient<IStudentService, StudentService>();
            services.AddTransient<IClassService, ClassService>();
            services.AddTransient<ICourseService, CourseService>();
            services.AddTransient<IExamService, ExamService>();
            services.AddTransient<ITeacherService, TeacherService>();
            services.AddTransient<IHomeService, HomeService>();
            services.AddTransient<IDetailCourseService, DetailCourseService>();
            #endregion
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.Use(async (context, next) =>
            {
                var token = context.Request.Cookies["Bearer"];
                if (!string.IsNullOrEmpty(token))
                {
                    context.Request.Headers.Add("Authorization", "Bearer " + token);
                }
                await next();
            });
            app.UseStatusCodePages(options =>
            {
                var response = options.HttpContext.Response;
                if (response.StatusCode == (int)HttpStatusCode.Unauthorized)
                {
                    response.Redirect("/Authentication/Login");
                }
                if (response.StatusCode == (int)HttpStatusCode.Forbidden)
                {
                    response.Redirect("/403");
                }
                if (response.StatusCode == (int)HttpStatusCode.NotFound)
                {
                    response.Redirect("/400");
                }
                return Task.CompletedTask;
            });

            app.UseAuthentication();
            app.UseRouting();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
