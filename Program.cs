using Hangfire;
using Hangfire.PostgreSql;

namespace HangfireExample
{
    class Program
    {
        static void Main(string[] args)
        {
            var connString =
                "Host=localhost;Port=5555;Database=postgres_hangfire;Username=postgres;Password=postgres;Pooling=true;Maximum Pool Size=50;";


            GlobalConfiguration.Configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseColouredConsoleLogProvider()
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseStorage(new PostgreSqlStorage(connString,

                    new PostgreSqlStorageOptions
                    {
                        SchemaName = "hangfire",            // название схемы в БД
                    PrepareSchemaIfNecessary = true,    // создаст таблицы сам
                    QueuePollInterval = TimeSpan.FromSeconds(10)  // интервал опроса очереди 

                    })); 

            BackgroundJob.Enqueue(() => Console.WriteLine("Hangfire Server started. Press any key to exit..."));

            using (var server = new BackgroundJobServer())
            {
                Console.ReadLine();
            }
        }
    }
}
