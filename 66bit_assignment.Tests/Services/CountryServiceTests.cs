using Microsoft.EntityFrameworkCore;
using Infrastructure.Repository;
using Infrastructure.Services.Implementations;
using _66bit_assignment.Tests.Fixtures;
using FluentAssertions;
using Xunit;
using Core.Exceptions;
using Features.Countries;
using Features.Countries.DTOs;

namespace _66bit_assignment.Tests.Services
{
    public class CountryServiceTests
    {
        [Fact]
        public async Task CreateAsync_Should_Create_Country()
        {
            var context = DbContextFactory.Create();

            var repository = new Repository<Country>(context);
            var service = new CountryService(repository);

            var dto = new CreateCountryDto
            {
                Name = "USA"
            };

            var id = await service.CreateAsync(dto);

            var country = await context.Countries
                .FirstOrDefaultAsync(x => x.Id == id);

            country.Should().NotBeNull();
            country!.Name.Should().Be("USA");
        }

        [Fact]
        public async Task DeleteAsync_Should_Remove_Country()
        {
            var context = DbContextFactory.Create();

            var country = new Country
            {
                Id = Guid.NewGuid(),
                Name = "Germany"
            };

            context.Countries.Add(country);

            await context.SaveChangesAsync();

            var repository = new Repository<Country>(context);
            var service = new CountryService(repository);

            await service.DeleteAsync(country.Id);

            var exists = await context.Countries
                .AnyAsync(x => x.Id == country.Id);

            exists.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteAsync_Should_Throw_When_NotFound()
        {
            var context = DbContextFactory.Create();

            var repository = new Repository<Country>(context);
            var service = new CountryService(repository);

            Func<Task> action = async () =>
                await service.DeleteAsync(Guid.NewGuid());

            await action.Should()
                .ThrowAsync<EntityNotFoundException>();
        }

        [Fact]
        public async Task GetAllAsync_Should_Return_Ordered_Countries()
        {
            var context = DbContextFactory.Create();

            context.Countries.AddRange(
                new Country { Name = "USA" },
                new Country { Name = "Brazil" });

            await context.SaveChangesAsync();

            var repository = new Repository<Country>(context);
            var service = new CountryService(repository);

            var result = await service.GetAllAsync();

            result.Should().HaveCount(2);

            result[0].Name.Should().Be("Brazil");
            result[1].Name.Should().Be("USA");
        }
    }
}