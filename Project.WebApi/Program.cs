using FluentValidation.AspNetCore;
using Project.WebApi.MapperResolvers;
using Project.Bll.DependencyResolvers;
using Project.Validator.Validators.Category;

namespace Project.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddFluentValidationClientsideAdapters();
            builder.Services.AddControllers().AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<CreateCategoryRequestModelValidator>());
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContextService(); //Context class'ýnýn middleware'e eklenmesi
            builder.Services.AddRepositoryService(); //Repository servisinin middleware'e eklenmesi
            builder.Services.AddManagerService(); //Manager servisinin middleware'e eklenmesi
            builder.Services.AddDtoMapperService(); //Dto mapper servisinin middleware'e eklenmesi
            builder.Services.AddVmMapperService(); //Vm Mapper servisinin middleware'e eklenmesi

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
