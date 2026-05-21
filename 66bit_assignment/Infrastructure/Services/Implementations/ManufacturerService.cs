using Microsoft.EntityFrameworkCore;
using Infrastructure.Services.Interfaces;
using Infrastructure.Repository;
using Features.Manufacturers;
using Features.Manufacturers.DTOs;
using Core.Shared.DTOs;
using Core.Exceptions;

namespace Infrastructure.Services.Implementations
{
    public class ManufacturerService : IManufacturerService
    {
        private readonly IRepository<Manufacturer> _repository;

        public ManufacturerService(IRepository<Manufacturer> repository)
        {
            _repository = repository;
        }

        public async Task<List<ManufacturerDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _repository.Query()
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => x.ToDto())
                .ToListAsync(cancellationToken);
        }

        public async Task<List<LookupDto>> GetLookupAsync(
            CancellationToken cancellationToken = default)
        {
            return await _repository.Query()
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new LookupDto
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<ManufacturerDto?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await _repository.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);

            if (entity is null)
            {
                return null;
            }

            return entity.ToDto();
        }

        public async Task<Guid> CreateAsync(
            CreateManufacturerDto dto,
            CancellationToken cancellationToken = default)
        {
            var entity = dto.ToEntity();

            await _repository.AddAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }

        public async Task UpdateAsync(
            UpdateManufacturerDto dto,
            CancellationToken cancellationToken = default)
        {
            var entity = await _repository.Query()
                .FirstOrDefaultAsync(
                    x => x.Id == dto.Id,
                    cancellationToken);

            if (entity is null)
            {
                throw new EntityNotFoundException(nameof(Manufacturer), dto.Id);
            }

            entity.Name = dto.Name;
            entity.Description = dto.Description;

            _repository.Update(entity);
            await _repository.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await _repository.Query()
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);

            if (entity is null)
            {
                throw new EntityNotFoundException(nameof(Manufacturer), id);
            }

            _repository.Delete(entity);
            await _repository.SaveChangesAsync(cancellationToken);
        }
    }
}