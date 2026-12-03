# TechService – Computer Repair Service

## Project Description

TechService is a C# console application designed to manage a computer repair service.

The application manages customers, their devices, repair orders, and repair tasks.

## Technologies Used

- C#
- .NET
- Entity Framework Core
- SQL Server
- Code First
- SQL Server Management Studio

## Project Structure

```text
TechService/
│
├── Data/
│   ├── Migrations/
│   └── TechServiceDbContext.cs
│
├── Entities/
│   ├── Customer.cs
│   ├── Device.cs
│   ├── RepairOrder.cs
│   ├── RepairTask.cs
│   └── DatabaseSeeder.cs
│
├── Program.cs
├── TechService.csproj
└── appSettings.json
```

## Database

Database name: `TechServiceDB`

The database contains four main tables:

- Customers
- Devices
- RepairOrders
- RepairTasks

## Database Relationships

- One customer can have many devices.
- One device belongs to one customer.
- One device can have many repair orders.
- One repair order belongs to one device.
- One repair order can have many repair tasks.
- One repair task belongs to one repair order.

All relationships are One-to-Many.

## Main Features

- Customer registration
- Device management
- Repair order registration
- Repair task management
- Tracking completed and unfinished repairs
- Calculating the total repair cost
- Viewing repair history

## Entity Framework Core

The project uses the Code First approach.

Database migrations are created using:

```powershell
Add-Migration InitialCreate
Update-Database
```

## Sample Data

The database contains the following sample records:

| Table | Number of Records |
|---|---:|
| Customers | 3 |
| Devices | 5 |
| RepairOrders | 6 |
| RepairTasks | 12 |

Total price of all repair tasks: **485.00**

## Repair Reports

The application provides reports for:

1. All customers and their devices.
2. All unfinished repair orders.
3. Repair tasks and total cost for each order.
4. Repair history of Lenovo ThinkPad T480 with serial number LT480-001.

## Author

TechService – Computer Service Exercise.
