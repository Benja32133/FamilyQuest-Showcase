using Microsoft.EntityFrameworkCore;

namespace FamilyQuest.IntegrationTests.Infrastructure;

public sealed class TestDatabaseTests
{
	[Fact]
	public async Task Database_ShouldBeCreatedSuccessfully()
	{
		// Arrange
		await using var database = new TestDatabase();

		// Act
		await database.InitializeAsync();

		await using var db = database.CreateDbContext();

		var canConnect =
			await db.Database.CanConnectAsync();

		// Assert
		Assert.True(canConnect);

		Assert.StartsWith(
			"FamilyQuest_Test_",
			database.DatabaseName);

		Assert.Equal(
			database.DatabaseName,
			db.Database.GetDbConnection().Database);

		Assert.Empty(await db.Families.ToListAsync());
		Assert.Empty(await db.Users.ToListAsync());
	}
}