using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechService.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Customers] (
                        [Id] int NOT NULL IDENTITY(1, 1),
                        [Name] nvarchar(100) NOT NULL,
                        [Phone] nvarchar(20) NULL,
                        CONSTRAINT [PK_Customers] PRIMARY KEY ([Id])
                    );
                END;

                IF OBJECT_ID(N'dbo.Devices', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[Devices] (
                        [Id] int NOT NULL IDENTITY(1, 1),
                        [Brand] nvarchar(50) NOT NULL,
                        [Model] nvarchar(100) NOT NULL,
                        [SerialNumber] nvarchar(50) NULL,
                        [CustomerId] int NOT NULL,
                        CONSTRAINT [PK_Devices] PRIMARY KEY ([Id])
                    );
                END;

                IF OBJECT_ID(N'dbo.RepairOrders', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[RepairOrders] (
                        [Id] int NOT NULL IDENTITY(1, 1),
                        [DeviceId] int NOT NULL,
                        [ReportedProblem] nvarchar(300) NOT NULL,
                        [CreatedOn] datetime2 NOT NULL,
                        [IsCompleted] bit NOT NULL,
                        CONSTRAINT [PK_RepairOrders] PRIMARY KEY ([Id])
                    );
                END;

                IF OBJECT_ID(N'dbo.RepairTasks', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[RepairTasks] (
                        [Id] int NOT NULL IDENTITY(1, 1),
                        [RepairOrderId] int NOT NULL,
                        [Description] nvarchar(100) NOT NULL,
                        [Price] decimal(10, 2) NOT NULL,
                        CONSTRAINT [PK_RepairTasks] PRIMARY KEY ([Id])
                    );
                END;

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Devices_CustomerId' AND object_id = OBJECT_ID(N'dbo.Devices'))
                    CREATE INDEX [IX_Devices_CustomerId] ON [dbo].[Devices] ([CustomerId]);
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RepairOrders_DeviceId' AND object_id = OBJECT_ID(N'dbo.RepairOrders'))
                    CREATE INDEX [IX_RepairOrders_DeviceId] ON [dbo].[RepairOrders] ([DeviceId]);
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RepairTasks_RepairOrderId' AND object_id = OBJECT_ID(N'dbo.RepairTasks'))
                    CREATE INDEX [IX_RepairTasks_RepairOrderId] ON [dbo].[RepairTasks] ([RepairOrderId]);

                IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Devices_Customers_CustomerId')
                    ALTER TABLE [dbo].[Devices] ADD CONSTRAINT [FK_Devices_Customers_CustomerId]
                        FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([Id]) ON DELETE CASCADE;
                IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RepairOrders_Devices_DeviceId')
                    ALTER TABLE [dbo].[RepairOrders] ADD CONSTRAINT [FK_RepairOrders_Devices_DeviceId]
                        FOREIGN KEY ([DeviceId]) REFERENCES [dbo].[Devices] ([Id]) ON DELETE CASCADE;
                IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RepairTasks_RepairOrders_RepairOrderId')
                    ALTER TABLE [dbo].[RepairTasks] ADD CONSTRAINT [FK_RepairTasks_RepairOrders_RepairOrderId]
                        FOREIGN KEY ([RepairOrderId]) REFERENCES [dbo].[RepairOrders] ([Id]) ON DELETE CASCADE;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RepairTasks");

            migrationBuilder.DropTable(
                name: "RepairOrders");

            migrationBuilder.DropTable(
                name: "Devices");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
