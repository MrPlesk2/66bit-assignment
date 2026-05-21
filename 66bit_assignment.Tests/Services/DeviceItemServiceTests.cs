using Infrastructure.Repository;
using Infrastructure.Services.Implementations;
using Core.Exceptions;
using Features.Countries;
using Features.DeviceItems;
using Features.DeviceTypes;
using Features.Manufacturers;
using FluentAssertions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Features.DeviceItems.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _66bit_assignment.Tests.Services
{
    public class DeviceItemServiceTests
    {
        [Fact]
        public async Task GetAllAsync_Should_Filter_By_Manufacturer()
        {
            var context = CreateContext();

            var manufacturer1 = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Apple"
            };

            var manufacturer2 = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Samsung"
            };

            var deviceType = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "Phone"
            };

            var country = new Country
            {
                Id = Guid.NewGuid(),
                Name = "USA"
            };

            context.AddRange(manufacturer1, manufacturer2, deviceType, country);

            context.DeviceItems.AddRange(
                new DeviceItem
                {
                    Id = Guid.NewGuid(),
                    Model = "iPhone",
                    Price = 2000,
                    ManufacturerId = manufacturer1.Id,
                    DeviceTypeId = deviceType.Id,
                    CountryId = country.Id
                },
                new DeviceItem
                {
                    Id = Guid.NewGuid(),
                    Model = "Galaxy",
                    Price = 1800,
                    ManufacturerId = manufacturer2.Id,
                    DeviceTypeId = deviceType.Id,
                    CountryId = country.Id
                });

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceItem>(context);
            var service = new DeviceItemService(repository);

            var filter = new DeviceItemFilterDto
            {
                ManufacturerId = manufacturer1.Id
            };

            var result = await service.GetAllAsync(filter);

            result.Items.Should().HaveCount(1);

            result.Items[0].Model.Should().Be("iPhone");
        }

        [Fact]
        public async Task GetAllAsync_Should_Filter_By_DeviceType()
        {
            var context = CreateContext();

            var manufacturer = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Apple"
            };

            var phone = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "Phone"
            };

            var tv = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "TV"
            };

            var country = new Country
            {
                Id = Guid.NewGuid(),
                Name = "USA"
            };

            context.AddRange(manufacturer, phone, tv, country);

            context.DeviceItems.AddRange(
                new DeviceItem
                {
                    Id = Guid.NewGuid(),
                    Model = "iPhone",
                    Price = 2000,
                    ManufacturerId = manufacturer.Id,
                    Manufacturer = manufacturer,
                    DeviceTypeId = phone.Id,
                    DeviceType = phone,
                    CountryId = country.Id,
                    Country = country
                },
                new DeviceItem
                {
                    Id = Guid.NewGuid(),
                    Model = "Apple TV",
                    Price = 3000,
                    ManufacturerId = manufacturer.Id,
                    Manufacturer = manufacturer,
                    DeviceTypeId = tv.Id,
                    DeviceType = tv,
                    CountryId = country.Id,
                    Country = country
                });

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceItem>(context);

            var service = new DeviceItemService(repository);

            var filter = new DeviceItemFilterDto
            {
                DeviceTypeId = phone.Id
            };

            var result = await service.GetAllAsync(filter);

            result.Items.Should().HaveCount(1);

            result.Items[0].Model.Should().Be("iPhone");
        }

        [Fact]
        public async Task GetFilterOptionsAsync_Should_Return_Filtered_Manufacturers_And_DeviceTypes()
        {
            var context = CreateContext();

            var apple = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Apple"
            };

            var samsung = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Samsung"
            };

            var phone = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "Phone"
            };

            var tv = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "TV"
            };

            var country = new Country
            {
                Id = Guid.NewGuid(),
                Name = "USA"
            };

            context.AddRange(apple, samsung, phone, tv, country);

            context.DeviceItems.AddRange(
                new DeviceItem
                {
                    Id = Guid.NewGuid(),
                    Model = "iPhone",
                    Price = 2000,
                    ManufacturerId = apple.Id,
                    Manufacturer = apple,
                    DeviceTypeId = phone.Id,
                    DeviceType = phone,
                    CountryId = country.Id,
                    Country = country
                },
                new DeviceItem
                {
                    Id = Guid.NewGuid(),
                    Model = "Samsung TV",
                    Price = 4000,
                    ManufacturerId = samsung.Id,
                    Manufacturer = samsung,
                    DeviceTypeId = tv.Id,
                    DeviceType = tv,
                    CountryId = country.Id,
                    Country = country
                });

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceItem>(context);

            var service = new DeviceItemService(repository);

            var filter = new DeviceItemFilterDto
            {
                ManufacturerId = apple.Id
            };

            var result = await service.GetFilterOptionsAsync(filter);

            result.DeviceTypes.Should().HaveCount(1);

            result.DeviceTypes[0].Name.Should().Be("Phone");
        }

        [Fact]
        public async Task GetAllAsync_Should_Filter_By_Price_Range()
        {
            var context = CreateContext();

            var manufacturer = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Apple"
            };

            var phone = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "Phone"
            };

            var country = new Country
            {
                Id = Guid.NewGuid(),
                Name = "USA"
            };

            context.AddRange(manufacturer, phone, country);

            context.DeviceItems.AddRange(
                new DeviceItem
                {
                    Id = Guid.NewGuid(),
                    Model = "Cheap",
                    Price = 500,
                    ManufacturerId = manufacturer.Id,
                    Manufacturer = manufacturer,
                    DeviceTypeId = phone.Id,
                    DeviceType = phone,
                    CountryId = country.Id,
                    Country = country
                },
                new DeviceItem
                {
                    Id = Guid.NewGuid(),
                    Model = "Expensive",
                    Price = 5000,
                    ManufacturerId = manufacturer.Id,
                    Manufacturer = manufacturer,
                    DeviceTypeId = phone.Id,
                    DeviceType = phone,
                    CountryId = country.Id,
                    Country = country
                });

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceItem>(context);

            var service = new DeviceItemService(repository);

            var filter = new DeviceItemFilterDto
            {
                PriceFrom = 1000,
                PriceTo = 6000
            };

            var result = await service.GetAllAsync(filter);

            result.Items.Should().HaveCount(1);

            result.Items[0].Model.Should().Be("Expensive");
        }

        [Fact]
        public async Task GetAllAsync_Should_Filter_By_Search()
        {
            var context = CreateContext();

            var manufacturer = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Apple"
            };

            var deviceType = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "Phone"
            };

            var country = new Country
            {
                Id = Guid.NewGuid(),
                Name = "USA"
            };

            context.AddRange(manufacturer, deviceType, country);

            context.DeviceItems.AddRange(
                new DeviceItem
                {
                    Id = Guid.NewGuid(),
                    Model = "iPhone 15",
                    Price = 2000,
                    ManufacturerId = manufacturer.Id,
                    DeviceTypeId = deviceType.Id,
                    CountryId = country.Id
                },
                new DeviceItem
                {
                    Id = Guid.NewGuid(),
                    Model = "Macbook",
                    Price = 5000,
                    ManufacturerId = manufacturer.Id,
                    DeviceTypeId = deviceType.Id,
                    CountryId = country.Id
                });

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceItem>(context);
            var service = new DeviceItemService(repository);

            var filter = new DeviceItemFilterDto
            {
                Search = "iphone"
            };

            var result = await service.GetAllAsync(filter);

            result.Items.Should().HaveCount(1);

            result.Items[0].Model.Should().Contain("iPhone");
        }

        [Fact]
        public async Task UpdateAsync_Should_Update_DeviceItem()
        {
            var context = CreateContext();

            var manufacturer = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Apple"
            };

            var deviceType = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "Phone"
            };

            var country = new Country
            {
                Id = Guid.NewGuid(),
                Name = "USA"
            };

            var item = new DeviceItem
            {
                Id = Guid.NewGuid(),
                Model = "iPhone 14",
                Price = 1500,
                ManufacturerId = manufacturer.Id,
                DeviceTypeId = deviceType.Id,
                CountryId = country.Id
            };

            context.AddRange(manufacturer, deviceType, country, item);

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceItem>(context);
            var service = new DeviceItemService(repository);

            var dto = new UpdateDeviceItemDto
            {
                Id = item.Id,
                Model = "iPhone 15",
                Price = 2500,
                ManufacturerId = manufacturer.Id,
                DeviceTypeId = deviceType.Id,
                CountryId = country.Id
            };

            await service.UpdateAsync(dto);

            var updated = await context.DeviceItems.FirstAsync();

            updated.Model.Should().Be("iPhone 15");
            updated.Price.Should().Be(2500);
        }

        [Fact]
        public async Task DeleteAsync_Should_Throw_When_NotFound()
        {
            var context = CreateContext();

            var repository = new Repository<DeviceItem>(context);
            var service = new DeviceItemService(repository);

            Func<Task> action = async () =>
                await service.DeleteAsync(Guid.NewGuid());

            await action.Should()
                .ThrowAsync<EntityNotFoundException>();
        }

        [Fact]
        public async Task CreateAsync_Should_Create_DeviceItem()
        {
            var context = CreateContext();

            var manufacturer = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Apple"
            };

            var deviceType = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "Phone"
            };

            var country = new Country
            {
                Id = Guid.NewGuid(),
                Name = "USA"
            };

            context.AddRange(manufacturer, deviceType, country);

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceItem>(context);
            var service = new DeviceItemService(repository);

            var dto = new CreateDeviceItemDto
            {
                Model = "iPhone 15",
                Price = 2500,
                ManufacturerId = manufacturer.Id,
                DeviceTypeId = deviceType.Id,
                CountryId = country.Id
            };

            var id = await service.CreateAsync(dto);

            var item = await context.DeviceItems
                .FirstOrDefaultAsync(x => x.Id == id);

            item.Should().NotBeNull();

            item!.Model.Should().Be("iPhone 15");
            item.Price.Should().Be(2500);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_DeviceItem()
        {
            var context = CreateContext();

            var manufacturer = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Apple"
            };

            var deviceType = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "Phone"
            };

            var country = new Country
            {
                Id = Guid.NewGuid(),
                Name = "USA"
            };

            var item = new DeviceItem
            {
                Id = Guid.NewGuid(),
                Model = "iPhone 15",
                Price = 2500,
                ManufacturerId = manufacturer.Id,
                Manufacturer = manufacturer,
                DeviceTypeId = deviceType.Id,
                DeviceType = deviceType,
                CountryId = country.Id,
                Country = country
            };

            context.AddRange(manufacturer, deviceType, country, item);

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceItem>(context);
            var service = new DeviceItemService(repository);

            var result = await service.GetByIdAsync(item.Id);

            result.Should().NotBeNull();

            result!.Model.Should().Be("iPhone 15");
            result.ManufacturerName.Should().Be("Apple");
        }

        [Fact]
        public async Task GetAllAsync_Should_Return_Correct_Page()
        {
            var context = CreateContext();

            var manufacturer = new Manufacturer
            {
                Id = Guid.NewGuid(),
                Name = "Apple"
            };

            var phone = new DeviceType
            {
                Id = Guid.NewGuid(),
                Name = "Phone"
            };

            var country = new Country
            {
                Id = Guid.NewGuid(),
                Name = "USA"
            };

            context.AddRange(manufacturer, phone, country);

            for (int i = 1; i <= 20; i++)
            {
                context.DeviceItems.Add(
                    new DeviceItem
                    {
                        Id = Guid.NewGuid(),
                        Model = $"Model {i}",
                        Price = 1000 + i,
                        ManufacturerId = manufacturer.Id,
                        Manufacturer = manufacturer,
                        DeviceTypeId = phone.Id,
                        DeviceType = phone,
                        CountryId = country.Id,
                        Country = country
                    });
            }

            await context.SaveChangesAsync();

            var repository = new Repository<DeviceItem>(context);

            var service = new DeviceItemService(repository);

            var result = await service.GetAllAsync(
                null,
                page: 2,
                pageSize: 5);

            result.Items.Should().HaveCount(5);

            result.Page.Should().Be(2);

            result.PageSize.Should().Be(5);

            result.TotalCount.Should().Be(20);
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
