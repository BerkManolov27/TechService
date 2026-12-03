using TechService.Data;
using TechService.Models;

namespace TechService;

public class DatabaseSeeder
{
    public static void Seed(TechServiceDbContext ctx)
    {
        var customers = new List<Customer>
        {
            new Customer
            {
                FullName = "Иван Петров",
                Phone = "0898898898",
                Email = "ivan.petrov@example.com",
            },
            new Customer
            {
                FullName = "Мария Георгиева",
                Phone = "0888123456",
                Email = "maria.georgieva@example.com",
            },
            new Customer
            {
                FullName = "Николай Димитров",
                Phone = "0877654321",
            },
        };

        var devices = new List<Device>
        {
            new Device
            {
                Brand = "Lenovo",
                Model = "ThinkPad T480",
                SerialNumber = "LT480-001",
                Customer = customers[0],
            },
            new Device
            {
                Brand = "Dell",
                Model = "OptiPlex 7070",
                SerialNumber = "DO7070-002",
                Customer = customers[0],
            },
            new Device
            {
                Brand = "HP",
                Model = "Pavilion 15",
                SerialNumber = "HP15-003",
                Customer = customers[1],
            },
            new Device
            {
                Brand = "Asus",
                Model = "VivoBook 15",
                SerialNumber = "AV15-004",
                Customer = customers[1],
            },
            new Device
            {
                Brand = "Acer",
                Model = "Aspire 5",
                SerialNumber = null,
                Customer = customers[2],
            },
        };

        var repairOrders = new List<RepairOrder>
        {
            new RepairOrder
            {
                Device = devices[0],
                ReportedProblem = "Прегрява и се изключва при натоварване.",
                CreatedOn = new DateTime(2026, 11, 2),
                IsCompleted = true,
            },
            new RepairOrder
            {
                Device = devices[0],
                ReportedProblem = "Вентилаторът издава силен шум.",
                CreatedOn = new DateTime(2026, 11, 20),
                IsCompleted = false,
            },
            new RepairOrder
            {
                Device = devices[1],
                ReportedProblem = "Операционната система не стартира.",
                CreatedOn = new DateTime(2026, 11, 5),
                IsCompleted = true,
            },
            new RepairOrder
            {
                Device = devices[2],
                ReportedProblem = "Появява се син екран при работа.",
                CreatedOn = new DateTime(2026, 11, 23),
                IsCompleted = false,
            },
            new RepairOrder
            {
                Device = devices[3],
                ReportedProblem = "Батерията не се зарежда.",
                CreatedOn = new DateTime(2026, 11, 25),
                IsCompleted = false,
            },
            new RepairOrder
            {
                Device = devices[4],
                ReportedProblem = "Устройството работи много бавно.",
                CreatedOn = new DateTime(2026, 11, 10),
                IsCompleted = true,
            },
        };

        var repairTasks = new List<RepairTask>
        {
            new RepairTask
            {
                RepairOrder = repairOrders[0],
                Description = "Почистване на охлаждането",
                Price = 40.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[0],
                Description = "Смяна на термопаста",
                Price = 25.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[1],
                Description = "Диагностика на вентилатора",
                Price = 30.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[1],
                Description = "Смяна на вентилатор",
                Price = 70.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[2],
                Description = "Преинсталация на операционната система",
                Price = 60.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[2],
                Description = "Инсталиране на драйвери",
                Price = 20.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[3],
                Description = "Диагностика на хардуера",
                Price = 25.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[3],
                Description = "Тест на оперативната памет",
                Price = 15.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[4],
                Description = "Ремонт на буксата за зареждане",
                Price = 80.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[4],
                Description = "Почистване на платката",
                Price = 30.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[5],
                Description = "Смяна на SSD",
                Price = 50.00m,
            },
            new RepairTask
            {
                RepairOrder = repairOrders[5],
                Description = "Клониране на данните",
                Price = 40.00m,
            },
        };

        ctx.Customers.AddRange(customers);
        ctx.Devices.AddRange(devices);
        ctx.RepairOrders.AddRange(repairOrders);
        ctx.RepairTasks.AddRange(repairTasks);
        ctx.SaveChanges();
    }
}