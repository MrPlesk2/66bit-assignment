using Infrastructure.Repository;
using Infrastructure.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Data;
using Features.DeviceTypes;
using Features.DeviceTypes.DTOs;

namespace _66bit_assignment.Tests.Services
{
    public class DeviceTypeServiceTests
    {
        [Fact]
        public async Task GetAllAsync_Should_Return_Ordered_DeviceTypes()
        {
            var context = CreateContext();

            context.DeviceTypes.AddRange(
                new DeviceType
                {
                    Name = "TV",
                    Description = "TV"
                },
                new DeviceType
                {
                    Name = "Phone",
                    Description = "Phone"
                });

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceType>(context);
            var service = new DeviceTypeService(repository);

            var result = await service.GetAllAsync();

            result.Should().HaveCount(2);

            result[0].Name.Should().Be("Phone");
            result[1].Name.Should().Be("TV");
        }

        [Fact]
        public async Task CreateAsync_Should_Create_DeviceType()
        {
            var context = CreateContext();

            var repository = new Repository<DeviceType>(context);
            var service = new DeviceTypeService(repository);

            var dto = new CreateDeviceTypeDto
            {
                Name = "Phone",
                Description = "Mobile devices"
            };

            var id = await service.CreateAsync(dto);

            var deviceType = await context.DeviceTypes
                .FirstOrDefaultAsync(x => x.Id == id);

            deviceType.Should().NotBeNull();

            deviceType!.Name.Should().Be("Phone");
            deviceType.Description.Should().Be("Mobile devices");
        }

        [Fact]
        public async Task UpdateAsync_Should_Update_DeviceType()
        {
            var context = CreateContext();

            var entity = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "TV",
                Description = "Old"
            };

            context.DeviceTypes.Add(entity);

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceType>(context);
            var service = new DeviceTypeService(repository);

            var dto = new UpdateDeviceTypeDto
            {
                Id = entity.Id,
                Name = "Phone",
                Description = "Updated"
            };

            await service.UpdateAsync(dto);

            var updated = await context.DeviceTypes.FirstAsync();

            updated.Name.Should().Be("Phone");
            updated.Description.Should().Be("Updated");
        }

        [Fact]
        public async Task DeleteAsync_Should_Remove_DeviceType()
        {
            var context = CreateContext();

            var entity = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "TV"
            };

            context.DeviceTypes.Add(entity);

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceType>(context);
            var service = new DeviceTypeService(repository);

            await service.DeleteAsync(entity.Id);

            var exists = await context.DeviceTypes
                .AnyAsync(x => x.Id == entity.Id);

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
