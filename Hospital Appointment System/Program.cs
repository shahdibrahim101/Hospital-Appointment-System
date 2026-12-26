using HospitalSystem.Data;
using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Appointment_System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<HospitalContext>(options =>
           options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<HospitalContext>();

                if (!context.Doctors.Any())
                {
                    context.Doctors.AddRange(
                        new Doctor
                        {
                            Name = "Ahmed Mohamed",
                            Specialization = "Cardiology",
                            Image = "doctor1.jpg"
                        },
                        new Doctor
                        {
                            Name = "Mona Ali",
                            Specialization = "Dermatology",
                            Image = "doctor2.jpg"
                        },
                        new Doctor
                        {
                            Name = "Omar Hassan",
                            Specialization = "Pediatrics",
                            Image = "doctor3.jpg"
                        },
                        new Doctor
                        {
                            Name = "Sara Mahmoud",
                            Specialization = "Dentistry",
                            Image = "doctor4.jpg"
                        },
                        new Doctor
                        {
                            Name = "Khaled Samir",
                            Specialization = "Neurology",
                            Image = "doctor5.jpg"
                        }
                    );

                    context.SaveChanges();
                }
            }

            app.Run();
        }
    }
}
