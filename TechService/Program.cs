using Microsoft.EntityFrameworkCore;
using TechService.Data;
using TechService.Models;

namespace TechService;

internal static class Program
{
    static void Main(string[] args)
    {
        using var ctx = new TechServiceDbContext();
        ctx.Database.Migrate();
        DatabaseSeeder.Seed(ctx);
    }
}