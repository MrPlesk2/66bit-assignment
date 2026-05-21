using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Shared.DTOs;
using Features.Countries;
using Features.Countries.DTOs;
using Features.DeviceItems;
using Features.DeviceItems.DTOs;
using Features.DeviceTypes;
using Features.DeviceTypes.DTOs;
using Features.Manufacturers;
using Features.Manufacturers.DTOs;
using Infrastructure.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using static MudBlazor.CategoryTypes;

namespace _66bit_assignment.Tests.Controllers
{
    public class CountriesControllerTests
    {
        private readonly Mock<ICountryService> _countryServiceMock;
        private readonly CountriesController _controller;

        public CountriesControllerTests()
        {
            _countryServiceMock = new Mock<ICountryService>(MockBehavior.Strict);
            _controller = new CountriesController(_countryServiceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOk_WithCountries()
        {
            var expected = new List<CountryDto>
            {
                new() { Id = Guid.NewGuid(), Name = "USA" },
                new() { Id = Guid.NewGuid(), Name = "Germany" }
            };

            _countryServiceMock
                .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetAll(CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _countryServiceMock.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetLookup_ReturnsOk_WithLookupItems()
        {
            var expected = new List<LookupDto>
            {
                new() { Id = Guid.NewGuid(), Name = "USA" }
            };

            _countryServiceMock
                .Setup(x => x.GetLookupAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetLookup(CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _countryServiceMock.Verify(x => x.GetLookupAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetById_WhenExists_ReturnsOk()
        {
            var id = Guid.NewGuid();
            var expected = new CountryDto { Id = id, Name = "USA" };

            _countryServiceMock
                .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetById(id, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _countryServiceMock.Verify(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetById_WhenMissing_ReturnsNotFound()
        {
            var id = Guid.NewGuid();

            _countryServiceMock
                .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((CountryDto?)null);

            var result = await _controller.GetById(id, CancellationToken.None);

            Assert.IsType<NotFoundResult>(result);

            _countryServiceMock.Verify(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WithNewId()
        {
            var dto = new CreateCountryDto { Name = "USA" };
            var id = Guid.NewGuid();

            _countryServiceMock
                .Setup(x => x.CreateAsync(dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(id);

            var result = await _controller.Create(dto, CancellationToken.None);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(CountriesController.GetById), created.ActionName);
            Assert.Equal(id, created.RouteValues!["id"]);
            Assert.Equal(id, created.Value);

            _countryServiceMock.Verify(x => x.CreateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent()
        {
            var id = Guid.NewGuid();

            _countryServiceMock
                .Setup(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var result = await _controller.Delete(id, CancellationToken.None);

            Assert.IsType<NoContentResult>(result);

            _countryServiceMock.Verify(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }
    }

    public class DeviceTypesControllerTests
    {
        private readonly Mock<IDeviceTypeService> _deviceTypeServiceMock;
        private readonly DeviceTypesController _controller;

        public DeviceTypesControllerTests()
        {
            _deviceTypeServiceMock = new Mock<IDeviceTypeService>(MockBehavior.Strict);
            _controller = new DeviceTypesController(_deviceTypeServiceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOk_WithDeviceTypes()
        {
            var expected = new List<DeviceTypeDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Phones", Description = "Mobile phones" }
            };

            _deviceTypeServiceMock
                .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetAll(CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _deviceTypeServiceMock.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetLookup_ReturnsOk_WithLookupItems()
        {
            var expected = new List<LookupDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Phones" }
            };

            _deviceTypeServiceMock
                .Setup(x => x.GetLookupAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetLookup(CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _deviceTypeServiceMock.Verify(x => x.GetLookupAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetById_WhenExists_ReturnsOk()
        {
            var id = Guid.NewGuid();
            var expected = new DeviceTypeDto
            {
                Id = id,
                Name = "Phones",
                Description = "Mobile phones"
            };

            _deviceTypeServiceMock
                .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetById(id, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _deviceTypeServiceMock.Verify(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetById_WhenMissing_ReturnsNotFound()
        {
            var id = Guid.NewGuid();

            _deviceTypeServiceMock
                .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((DeviceTypeDto?)null);

            var result = await _controller.GetById(id, CancellationToken.None);

            Assert.IsType<NotFoundResult>(result);

            _deviceTypeServiceMock.Verify(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WithNewId()
        {
            var dto = new CreateDeviceTypeDto { Name = "Phones", Description = "Mobile phones" };
            var id = Guid.NewGuid();

            _deviceTypeServiceMock
                .Setup(x => x.CreateAsync(dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(id);

            var result = await _controller.Create(dto, CancellationToken.None);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(DeviceTypesController.GetById), created.ActionName);
            Assert.Equal(id, created.RouteValues!["id"]);
            Assert.Equal(id, created.Value);

            _deviceTypeServiceMock.Verify(x => x.CreateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Update_ReturnsNoContent()
        {
            var dto = new UpdateDeviceTypeDto
            {
                Id = Guid.NewGuid(),
                Name = "Phones",
                Description = "Mobile phones"
            };

            _deviceTypeServiceMock
                .Setup(x => x.UpdateAsync(dto, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var result = await _controller.Update(dto, CancellationToken.None);

            Assert.IsType<NoContentResult>(result);

            _deviceTypeServiceMock.Verify(x => x.UpdateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent()
        {
            var id = Guid.NewGuid();

            _deviceTypeServiceMock
                .Setup(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var result = await _controller.Delete(id, CancellationToken.None);

            Assert.IsType<NoContentResult>(result);

            _deviceTypeServiceMock.Verify(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }
    }

    public class ManufacturersControllerTests
    {
        private readonly Mock<IManufacturerService> _manufacturerServiceMock;
        private readonly ManufacturersController _controller;

        public ManufacturersControllerTests()
        {
            _manufacturerServiceMock = new Mock<IManufacturerService>(MockBehavior.Strict);
            _controller = new ManufacturersController(_manufacturerServiceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOk_WithManufacturers()
        {
            var expected = new List<ManufacturerDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Samsung", Description = "Manufacturer" }
            };

            _manufacturerServiceMock
                .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetAll(CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _manufacturerServiceMock.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetLookup_ReturnsOk_WithLookupItems()
        {
            var expected = new List<LookupDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Samsung" }
            };

            _manufacturerServiceMock
                .Setup(x => x.GetLookupAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetLookup(CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _manufacturerServiceMock.Verify(x => x.GetLookupAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetById_WhenExists_ReturnsOk()
        {
            var id = Guid.NewGuid();
            var expected = new ManufacturerDto
            {
                Id = id,
                Name = "Samsung",
                Description = "Manufacturer"
            };

            _manufacturerServiceMock
                .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetById(id, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _manufacturerServiceMock.Verify(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetById_WhenMissing_ReturnsNotFound()
        {
            var id = Guid.NewGuid();

            _manufacturerServiceMock
                .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((ManufacturerDto?)null);

            var result = await _controller.GetById(id, CancellationToken.None);

            Assert.IsType<NotFoundResult>(result);

            _manufacturerServiceMock.Verify(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WithNewId()
        {
            var dto = new CreateManufacturerDto { Name = "Samsung", Description = "Manufacturer" };
            var id = Guid.NewGuid();

            _manufacturerServiceMock
                .Setup(x => x.CreateAsync(dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(id);

            var result = await _controller.Create(dto, CancellationToken.None);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(ManufacturersController.GetById), created.ActionName);
            Assert.Equal(id, created.RouteValues!["id"]);
            Assert.Equal(id, created.Value);

            _manufacturerServiceMock.Verify(x => x.CreateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Update_ReturnsNoContent()
        {
            var dto = new UpdateManufacturerDto
            {
                Id = Guid.NewGuid(),
                Name = "Samsung",
                Description = "Updated description"
            };

            _manufacturerServiceMock
                .Setup(x => x.UpdateAsync(dto, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var result = await _controller.Update(dto, CancellationToken.None);

            Assert.IsType<NoContentResult>(result);

            _manufacturerServiceMock.Verify(x => x.UpdateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent()
        {
            var id = Guid.NewGuid();

            _manufacturerServiceMock
                .Setup(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var result = await _controller.Delete(id, CancellationToken.None);

            Assert.IsType<NoContentResult>(result);

            _manufacturerServiceMock.Verify(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }
    }

    public class DeviceItemsControllerTests
    {
        private readonly Mock<IDeviceItemService> _deviceItemServiceMock;
        private readonly DeviceItemsController _controller;

        public DeviceItemsControllerTests()
        {
            _deviceItemServiceMock = new Mock<IDeviceItemService>(MockBehavior.Strict);
            _controller = new DeviceItemsController(_deviceItemServiceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOk_WithPagedResult()
        {
            var filter = new DeviceItemFilterDto
            {
                Search = "iphone",
                PriceFrom = 1000,
                PriceTo = 3000
            };

            var expected = new PagedResultDto<DeviceItemDto>
            {
                Items = new List<DeviceItemDto>
                {
                    new()
                    {
                        Id = Guid.NewGuid(),
                        Model = "iPhone 15",
                        Price = 2500
                    }
                },
                TotalCount = 1,
                Page = 1,
                PageSize = 10
            };

            _deviceItemServiceMock
                .Setup(x => x.GetAllAsync(filter, 1, 10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetAll(filter, 1, 10, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _deviceItemServiceMock.Verify(x => x.GetAllAsync(filter, 1, 10, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetFilterOptions_ReturnsOk_WithOptions()
        {
            var filter = new DeviceItemFilterDto
            {
                ManufacturerId = Guid.NewGuid(),
                PriceFrom = 1000,
                PriceTo = 3000
            };

            var expected = new DeviceItemFiltersOptionsDto
            {
                Manufacturers = new List<LookupDto>
                {
                    new() { Id = Guid.NewGuid(), Name = "Apple" }
                },
                DeviceTypes = new List<LookupDto>
                {
                    new() { Id = Guid.NewGuid(), Name = "Phone" }
                }
            };

            _deviceItemServiceMock
                .Setup(x => x.GetFilterOptionsAsync(filter, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetFilterOptions(filter, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _deviceItemServiceMock.Verify(x => x.GetFilterOptionsAsync(filter, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetById_WhenExists_ReturnsOk()
        {
            var id = Guid.NewGuid();
            var expected = new DeviceItemDto
            {
                Id = id,
                Model = "Galaxy S24",
                Price = 3000
            };

            _deviceItemServiceMock
                .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var result = await _controller.GetById(id, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Same(expected, ok.Value);

            _deviceItemServiceMock.Verify(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetById_WhenMissing_ReturnsNotFound()
        {
            var id = Guid.NewGuid();

            _deviceItemServiceMock
                .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((DeviceItemDto?)null);

            var result = await _controller.GetById(id, CancellationToken.None);

            Assert.IsType<NotFoundResult>(result);

            _deviceItemServiceMock.Verify(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WithNewId()
        {
            var dto = new CreateDeviceItemDto
            {
                Model = "iPhone 15",
                Price = 2500,
                ImageUrl = "https://example.com/iphone.png",
                ManufacturerId = Guid.NewGuid(),
                DeviceTypeId = Guid.NewGuid(),
                CountryId = Guid.NewGuid()
            };

            var id = Guid.NewGuid();

            _deviceItemServiceMock
                .Setup(x => x.CreateAsync(dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync(id);

            var result = await _controller.Create(dto, CancellationToken.None);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(DeviceItemsController.GetById), created.ActionName);
            Assert.Equal(id, created.RouteValues!["id"]);
            Assert.Equal(id, created.Value);

            _deviceItemServiceMock.Verify(x => x.CreateAsync(dto, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Update_SetsRouteIdOnDto_AndReturnsNoContent()
        {
            var routeId = Guid.NewGuid();
            var dto = new UpdateDeviceItemDto
            {
                Id = Guid.Empty,
                Model = "iPhone 15",
                Price = 2500,
                ImageUrl = "https://example.com/iphone.png",
                ManufacturerId = Guid.NewGuid(),
                DeviceTypeId = Guid.NewGuid(),
                CountryId = Guid.NewGuid()
            };

            UpdateDeviceItemDto? passedDto = null;

            _deviceItemServiceMock
                .Setup(x => x.UpdateAsync(It.IsAny<UpdateDeviceItemDto>(), It.IsAny<CancellationToken>()))
                .Callback<UpdateDeviceItemDto, CancellationToken>((d, _) => passedDto = d)
                .Returns(Task.CompletedTask);

            var result = await _controller.Update(routeId, dto, CancellationToken.None);

            Assert.IsType<NoContentResult>(result);
            Assert.NotNull(passedDto);
            Assert.Equal(routeId, passedDto!.Id);
            Assert.Equal("iPhone 15", passedDto.Model);

            _deviceItemServiceMock.Verify(x => x.UpdateAsync(It.IsAny<UpdateDeviceItemDto>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent()
        {
            var id = Guid.NewGuid();

            _deviceItemServiceMock
                .Setup(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var result = await _controller.Delete(id, CancellationToken.None);

            Assert.IsType<NoContentResult>(result);

            _deviceItemServiceMock.Verify(x => x.DeleteAsync(id, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}