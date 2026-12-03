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
        RepairStoryForLenovoThinkPadT480(ctx);
    }
       
    static void EveryClientAndDevice(TechServiceDbContext ctx)
    {
        var customers = ctx.Customers
            .OrderBy(customer => customer.FullName)
            .Select(customer => new
            {
                customer.FullName,
                customer.Phone,
                Devices = customer.Devices
                    .Select(device => new
                    {
                        device.Brand,
                        device.Model,
                        device.SerialNumber
                    })
                    .ToList()
            })
            .ToList();

        foreach (var customer in customers)
        {
            Console.WriteLine($"Customer Name: {customer.FullName} | Customer Phone: {customer.Phone}");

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
            .OrderBy(repairOrder => repairOrder.CreatedOn)
            .Select(repairOrder => new
            {
                ClientName = repairOrder.Device.Customer.FullName,
                DeviceBrand = repairOrder.Device.Brand,
                DeviceModel = repairOrder.Device.Model,
                repairOrder.ReportedProblem,
                repairOrder.CreatedOn
            })
            .ToList();

        if (repairOrders.Count == 0)
        {
            Console.WriteLine("There are no unfinished requests.");
            return;
        }

        foreach (var repairOrder in repairOrders)
        {
            Console.WriteLine(
                $"Client: {repairOrder.ClientName} | " + 
                $"Device: {repairOrder.DeviceBrand} {repairOrder.DeviceModel} | " + 
                $"Problem: {repairOrder.ReportedProblem} | " + 
                $"Date of adoption: {repairOrder.CreatedOn:dd.MM.yyyy}");
        }
    }
    
    static void ActivitiesAndTotalPrice(TechServiceDbContext ctx)
    {
        var repairOrders = ctx.RepairOrders
            .OrderBy(repairOrder => repairOrder.CreatedOn)
            .Select(repairOrder => new
            {
                repairOrder.Id,
                ClientName = repairOrder.Device.Customer.FullName,
                DeviceBrand = repairOrder.Device.Brand,
                DeviceModel = repairOrder.Device.Model,
                repairOrder.ReportedProblem,
                repairOrder.CreatedOn,
                Activities = repairOrder.RepairTasks
                    .Select(task => new
                    {
                        task.Description,
                        task.Price
                    })
                    .ToList()
            })
            .ToList();

        if (repairOrders.Count == 0)
        {
            Console.WriteLine("There are no repair requests.");
            return;
        }

        foreach (var repairOrder in repairOrders)
        {
            Console.WriteLine(
                $"Request #{repairOrder.Id} | Client: {repairOrder.ClientName} | " +
                $"Device: {repairOrder.DeviceBrand} {repairOrder.DeviceModel} | " +
                $"Problem: {repairOrder.ReportedProblem} | " +
                $"Date: {repairOrder.CreatedOn:dd.MM.yyyy}");

            foreach (var activity in repairOrder.Activities)
            {
                Console.WriteLine($"  - {activity.Description}: {activity.Price:F2}");
            }

            var totalPrice = repairOrder.Activities.Sum(activity => activity.Price);
            Console.WriteLine($"Total price: {totalPrice:F2}");
        }
    }

    static void RepairStoryForLenovoThinkPadT480(TechServiceDbContext ctx)
    {
        var repairOrders = ctx.RepairOrders
            .Where(repairOrder => repairOrder.Device.SerialNumber == "LT480-001")
            .OrderBy(repairOrder => repairOrder.CreatedOn)
            .Select(repairOrder => new
            {
                repairOrder.Id,
                DeviceBrand = repairOrder.Device.Brand,
                DeviceModel = repairOrder.Device.Model,
                repairOrder.ReportedProblem,
                repairOrder.CreatedOn,
                repairOrder.IsCompleted,
                Activities = repairOrder.RepairTasks
                    .Select(task => new
                    {
                        task.Description,
                        task.Price
                    })
                    .ToList()
            })
            .ToList();

        if (repairOrders.Count == 0)
        {
            Console.WriteLine("No repairs found for serial number LT480-001.");
            return;
        }

        Console.WriteLine("Repair history for Lenovo ThinkPad T480 (LT480-001):");
        foreach (var repairOrder in repairOrders)
        {
            Console.WriteLine(
                $"Order #{repairOrder.Id} | {repairOrder.CreatedOn:dd.MM.yyyy} | " +
                $"{(repairOrder.IsCompleted ? "Completed" : "In progress")}");
            Console.WriteLine($"Problem: {repairOrder.ReportedProblem}");

            foreach (var activity in repairOrder.Activities)
            {
                Console.WriteLine($"  - {activity.Description}: {activity.Price:F2} lv.");
            }

            var totalPrice = repairOrder.Activities.Sum(activity => activity.Price);
            Console.WriteLine($"Total: {totalPrice:F2} lv.");   
        }
    }
}