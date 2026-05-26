using System.Data;
using MediTracker.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<MediTrackerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MediTrackerDbContext>();
    db.Database.EnsureCreated();
    await EnsureSchemaAsync(db);
}

app.MapControllers();

app.Run();

static async Task EnsureSchemaAsync(MediTrackerDbContext db)
{
    var connection = db.Database.GetDbConnection();
    var shouldClose = connection.State != ConnectionState.Open;

    if (shouldClose)
    {
        await connection.OpenAsync();
    }

    await EnsureColumnAsync(connection, "Users", "FullName", "NVARCHAR(150) NULL");
    await EnsureColumnAsync(connection, "Users", "Email", "NVARCHAR(200) NULL");
    await EnsureColumnAsync(connection, "Users", "PasswordHash", "NVARCHAR(500) NULL");
    await EnsureColumnAsync(connection, "Users", "AuthToken", "NVARCHAR(200) NULL");

    await EnsureColumnAsync(connection, "Medicines", "Dosage", "NVARCHAR(100) NULL");
    await EnsureColumnAsync(connection, "Medicines", "Notes", "NVARCHAR(500) NULL");
    await EnsureColumnAsync(connection, "Medicines", "ReminderTime", "TIME NULL");

    await EnsureDoctorsTableAsync(connection);

    if (shouldClose)
    {
        await connection.CloseAsync();
    }
}

static async Task EnsureColumnAsync(System.Data.Common.DbConnection connection, string tableName, string columnName, string sqlType)
{
    var checkCommand = connection.CreateCommand();
    checkCommand.CommandText = """
        SELECT COUNT(*)
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
        """;

    var tableParam = checkCommand.CreateParameter();
    tableParam.ParameterName = "@tableName";
    tableParam.Value = tableName;
    checkCommand.Parameters.Add(tableParam);

    var columnParam = checkCommand.CreateParameter();
    columnParam.ParameterName = "@columnName";
    columnParam.Value = columnName;
    checkCommand.Parameters.Add(columnParam);

    var exists = Convert.ToInt32(await checkCommand.ExecuteScalarAsync()) > 0;
    if (exists)
    {
        return;
    }

    var alterCommand = connection.CreateCommand();
    alterCommand.CommandText = $"ALTER TABLE [{tableName}] ADD [{columnName}] {sqlType};";
    await alterCommand.ExecuteNonQueryAsync();
}

static async Task EnsureDoctorsTableAsync(System.Data.Common.DbConnection connection)
{
    var command = connection.CreateCommand();
    command.CommandText = """
        IF OBJECT_ID(N'[Doctors]', N'U') IS NULL
        BEGIN
            CREATE TABLE [Doctors] (
                [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                [FullName] NVARCHAR(150) NOT NULL,
                [Specialization] NVARCHAR(150) NOT NULL,
                [PhoneNumber] NVARCHAR(50) NOT NULL,
                [WhatsAppNumber] NVARCHAR(50) NOT NULL,
                [ClinicName] NVARCHAR(150) NOT NULL,
                [AvailableDays] NVARCHAR(100) NOT NULL,
                [AvailableTime] NVARCHAR(100) NOT NULL,
                [IsActive] BIT NOT NULL CONSTRAINT [DF_Doctors_IsActive] DEFAULT(1),
                [CreatedUtc] DATETIME2 NOT NULL CONSTRAINT [DF_Doctors_CreatedUtc] DEFAULT (SYSUTCDATETIME())
            );
        END
        """;

    await command.ExecuteNonQueryAsync();
}
