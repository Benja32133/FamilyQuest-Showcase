using FamilyQuest.Application.Security;
using FamilyQuest.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FamilyQuest.IntegrationTests.Infrastructure;

public sealed class TestDataSeederTests
{
	[Fact]
	public async Task Seeder_ShouldCreateExpectedTestData()
	{
		// Arrange
		await using var database = new TestDatabase();

		await database.InitializeAsync();

		var seeder = new TestDataSeeder(database);

		// Act
		var owner = await seeder.CreateUserAsync();

		var parent = await seeder.CreateUserAsync();

		var admin = await seeder.CreateUserAsync(
			isPlatformAdmin: true);

		var family = await seeder.CreateFamilyAsync(
			"Testfamilien",
			owner.Id);

		await seeder.AddFamilyMemberAsync(
			family.Id,
			parent.Id);

		var factory = new TestDbContextFactory(database);

		await using var db =
			await factory.CreateDbContextAsync();

		// Assert
		Assert.Equal(3, await db.Users.CountAsync());

		Assert.Equal(1, await db.Families.CountAsync());

		Assert.Equal(2, await db.FamilyMembers.CountAsync());

		Assert.True(await db.FamilyMembers.AnyAsync(
			member =>
				member.FamilyId == family.Id &&
				member.UserId == owner.Id &&
				member.Role == FamilyRole.Owner));

		Assert.True(await db.FamilyMembers.AnyAsync(
			member =>
				member.FamilyId == family.Id &&
				member.UserId == parent.Id &&
				member.Role == FamilyRole.Parent));

		var adminRole = await db.Roles.SingleAsync(
			role => role.Name == PlatformRoles.PlatformAdmin);

		Assert.True(await db.UserRoles.AnyAsync(
			userRole =>
				userRole.UserId == admin.Id &&
				userRole.RoleId == adminRole.Id));
	}
}