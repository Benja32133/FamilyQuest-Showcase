using FamilyQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FamilyQuest.IntegrationTests.Infrastructure;

public sealed class TestDatabase : IAsyncDisposable
{
	private readonly string databaseName =
		$"FamilyQuest_Test_{Guid.NewGuid():N}";

	private readonly DbContextOptions<ApplicationDbContext> options;

	public TestDatabase()
	{
		var connectionString =
			$"Server=localhost;" +
			$"Database={databaseName};" +
			"Trusted_Connection=True;" +
			"TrustServerCertificate=True;";

		options = new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseSqlServer(connectionString)
			.Options;
	}

	public string DatabaseName => databaseName;

	public ApplicationDbContext CreateDbContext()
	{
		return new ApplicationDbContext(options);
	}

	public async Task InitializeAsync()
	{
		await using var db = CreateDbContext();

		await db.Database.MigrateAsync();
	}

	public async ValueTask DisposeAsync()
	{
		await using var db = CreateDbContext();

		var actualDatabaseName =
			db.Database.GetDbConnection().Database;

		if (!actualDatabaseName.StartsWith(
				"FamilyQuest_Test_",
				StringComparison.Ordinal) ||
			actualDatabaseName != databaseName)
		{
			throw new InvalidOperationException(
				"Forsøg på at slette en ugyldig testdatabase.");
		}

		await db.Database.EnsureDeletedAsync();
	}
}