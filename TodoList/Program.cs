namespace LoanHubAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddSingleton<LoanHubAPI.Repositories.ILoanOfferRepository, LoanHubAPI.Repositories.InMemoryLoanOfferRepository>();
            builder.Services.AddSingleton<LoanHubAPI.Services.ILoanOfferService, LoanHubAPI.Services.LoanOfferService>();

            var app = builder.Build();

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
