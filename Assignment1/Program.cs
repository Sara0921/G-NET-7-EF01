using Microsoft.Extensions.Options;

namespace Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            bool wasCreated = context.Database.EnsureCreated();

            if (wasCreated)
                Console.WriteLine("✔ Database created successfully!");
        }
    }
}
