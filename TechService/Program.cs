using Microsoft.EntityFrameworkCore;
using TechService.Data;
using TechService.Models;

namespace TechService;

internal static class Program
{
    static void Main(string[] args)
    {
        using var ctx = new TechServiceDbContext();
        //ctx.Database.Migrate();
        //DatabaseSeeder.Seed(ctx);
        UnfinishedRepairOrders(ctx);
    }
        //.Include() зарежда предватиелно посочените данни с оригиналните данни.
    static void EveryClientAndDevice(TechServiceDbContext ctx)
    {
        var customers = ctx.Customers
            .Include(customer => customer.Devices)
            .OrderBy(customer => customer.Name)
            .ToList();

        foreach (var customer in customers)
        {
            Console.WriteLine($"Customer Name: {customer.Name} | Customer Phone: {customer.Phone}");

            if (customer.Devices.Count == 0)
            {
                Console.WriteLine("No registered devices.");
                continue;
            }

            foreach (var device in customer.Devices)
            {
                Console.WriteLine($"  - {device.Brand} {device.Model} | Serial Number: {device.SerialNumber}");
            }
        }
    }

    static void UnfinishedRepairOrders(TechServiceDbContext ctx)
    {
        var repairOrders = ctx.RepairOrders
            .Where(repairOrder => !repairOrder.IsCompleted)
            .Include(repairOrder => repairOrder.Device)
                .ThenInclude(device => device.Customer)
            .OrderBy(repairOrder => repairOrder.CreatedOn)
            .ToList();

        if (repairOrders.Count == 0)
        {
            Console.WriteLine("There are no unfinished requests.");
            return;
        }

        foreach (var repairOrder in repairOrders)
        {
            Console.WriteLine(
                $"Client: {repairOrder.Device.Customer.Name} | " + 
                $"Device: {repairOrder.Device.Brand} {repairOrder.Device.Model} | " + 
                $"Problem: {repairOrder.ReportedProblem} | " + 
                $"Date of adoption: {repairOrder.CreatedOn:dd.MM.yyyy}");
        }
    }
}