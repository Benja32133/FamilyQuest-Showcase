using FamilyQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FamilyQuest.IntegrationTests.Infrastructure;

public sealed class TestDbContextFactory(
	TestDatabase database)
	: IDbContextFactory<ApplicationDbContext>
{
	public ApplicationDbContext CreateDbContext()
	{
		return database.CreateDbContext();
	}

	public Task<ApplicationDbContext> CreateDbContextAsync(
		CancellationToken cancellationToken = default)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return Task.FromResult(CreateDbContext());
	}
}