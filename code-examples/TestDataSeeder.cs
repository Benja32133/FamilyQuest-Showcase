using FamilyQuest.Application.Security;
using FamilyQuest.Domain.Entities;
using FamilyQuest.Domain.Enums;
using FamilyQuest.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FamilyQuest.IntegrationTests.Infrastructure;

public sealed class TestDataSeeder(
	TestDatabase database)
{
	public async Task<ApplicationUser> CreateUserAsync(
		bool isPlatformAdmin = false)
	{
		await using var db = database.CreateDbContext();

		var userId = Guid.NewGuid().ToString();
		var email = $"{userId}@familyquest.test";

		var user = new ApplicationUser
		{
			Id = userId,
			UserName = email,
			NormalizedUserName = email.ToUpperInvariant(),
			Email = email,
			NormalizedEmail = email.ToUpperInvariant(),
			EmailConfirmed = true,
			SecurityStamp = Guid.NewGuid().ToString(),
			ConcurrencyStamp = Guid.NewGuid().ToString()
		};

		db.Users.Add(user);

		if (isPlatformAdmin)
		{
			var normalizedRoleName =
				PlatformRoles.PlatformAdmin.ToUpperInvariant();

			var role = await db.Roles.SingleOrDefaultAsync(
				role => role.NormalizedName == normalizedRoleName);

			if (role is null)
			{
				role = new IdentityRole
				{
					Id = Guid.NewGuid().ToString(),
					Name = PlatformRoles.PlatformAdmin,
					NormalizedName = normalizedRoleName,
					ConcurrencyStamp = Guid.NewGuid().ToString()
				};

				db.Roles.Add(role);
			}

			db.UserRoles.Add(new IdentityUserRole<string>
			{
				UserId = user.Id,
				RoleId = role.Id
			});
		}

		await db.SaveChangesAsync();

		return user;
	}

	public async Task<Family> CreateFamilyAsync(
		string name,
		string ownerUserId)
	{
		await using var db = database.CreateDbContext();

		var family = new Family
		{
			Name = name,
			CreatedAtUtc = DateTime.UtcNow
		};

		family.Members.Add(new FamilyMember
		{
			FamilyId = family.Id,
			UserId = ownerUserId,
			Role = FamilyRole.Owner,
			JoinedAtUtc = DateTime.UtcNow
		});

		db.Families.Add(family);

		await db.SaveChangesAsync();

		return family;
	}

	public async Task AddFamilyMemberAsync(
		Guid familyId,
		string userId,
		FamilyRole role = FamilyRole.Parent)
	{
		await using var db = database.CreateDbContext();

		var member = new FamilyMember
		{
			FamilyId = familyId,
			UserId = userId,
			Role = role,
			JoinedAtUtc = DateTime.UtcNow
		};

		db.FamilyMembers.Add(member);

		await db.SaveChangesAsync();
	}

	public async Task AssignPlatformAdminRoleAsync(
		string userId)
	{
		await using var db = database.CreateDbContext();

		var normalizedRoleName =
			PlatformRoles.PlatformAdmin.ToUpperInvariant();

		var role = await db.Roles.SingleOrDefaultAsync(
			role => role.NormalizedName == normalizedRoleName);

		if (role is null)
		{
			role = new IdentityRole
			{
				Id = Guid.NewGuid().ToString(),
				Name = PlatformRoles.PlatformAdmin,
				NormalizedName = normalizedRoleName,
				ConcurrencyStamp = Guid.NewGuid().ToString()
			};

			db.Roles.Add(role);
		}

		var alreadyAssigned = await db.UserRoles.AnyAsync(
			userRole =>
				userRole.UserId == userId &&
				userRole.RoleId == role.Id);

		if (!alreadyAssigned)
		{
			db.UserRoles.Add(new IdentityUserRole<string>
			{
				UserId = userId,
				RoleId = role.Id
			});
		}

		await db.SaveChangesAsync();
	}
}