using Infrastructure.Repository;
using Infrastructure.Services.Implementations;
using Core.Exceptions;
using Features.Manufacturers;
using Features.Manufacturers.DTOs;
using FluentAssertions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _66bit_assignment.Tests.Services
{
    public class ManufacturerServiceTests
    {
        [Fact]
        public async Task UpdateAsync_Should_Update_Manufacturer()
        {
            var context = CreateContext();

            var manufacturer = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Samsung",
                Description = "Old"
            };

            context.Manufacturers.Add(manufacturer);
            await context.SaveChangesAsync();

            var repository = new Repository<Manufacturer>(context);
            var service = new ManufacturerService(repository);

            var dto = new UpdateManufacturerDto
            {
                Id = manufacturer.Id,
                Name = "Apple",
                Description = "New"
            };

            await service.UpdateAsync(dto);

            var updated = await context.Manufacturers.FirstAsync();

            updated.Name.Should().Be("Apple");
            updated.Description.Should().Be("New");
        }

        [Fact]
        public async Task UpdateAsync_Should_Throw_When_NotFound()
        {
            var context = CreateContext();

            var repository = new Repository<Manufacturer>(context);
            var service = new ManufacturerService(repository);

            var dto = new UpdateManufacturerDto
            {
                Id = Guid.NewGuid(),
                Name = "Apple",
                Description = "Test"
            };

            Func<Task> action = async () =>
                await service.UpdateAsync(dto);

            await action.Should()
                .ThrowAsync<EntityNotFoundException>();
        }

        [Fact]
        public async Task CreateAsync_Should_Create_Manufacturer()
        {
            var context = CreateContext();

            var repository = new Repository<Manufacturer>(context);
            var service = new ManufacturerService(repository);

            var dto = new CreateManufacturerDto
            {
                Name = "Apple",
                Description = "Phones"
            };

            var id = await service.CreateAsync(dto);

            var manufacturer = await context.Manufacturers
                .FirstOrDefaultAsync(x => x.Id == id);

            manufacturer.Should().NotBeNull();

            manufacturer!.Name.Should().Be("Apple");
            manufacturer.Description.Should().Be("Phones");
        }

        [Fact]
        public async Task DeleteAsync_Should_Remove_Manufacturer()
        {
            var context = CreateContext();

            var manufacturer = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Samsung"
            };

            context.Manufacturers.Add(manufacturer);

            await context.SaveChangesAsync();

            var repository = new Repository<Manufacturer>(context);
            var service = new ManufacturerService(repository);

            await service.DeleteAsync(manufacturer.Id);

            var exists = await context.Manufacturers
                .AnyAsync(x => x.Id == manufacturer.Id);

            exists.Should().BeFalse();
        }

        private static AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }
    }
}
