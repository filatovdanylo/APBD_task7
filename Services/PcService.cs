using APBD_task7.DTOs;
using APBD_task7.Infrastructure;
using APBD_task7.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD_task7.Services
{
    public class PcService : IPcService
    {

        private readonly ApplicationDbContext _dbContext;

        public PcService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PcResponseDto> Create(RequestPcDto newPc)
        {
            var pc = MapDtoToPc(newPc);

            _dbContext.Add(pc);
            await _dbContext.SaveChangesAsync();

            return MapPcToResponseDto(pc);
        }

        public async Task<bool> Delete(int id)
        {
            var pc = await _dbContext.PCs.FindAsync(id);

            if (pc == null)
            {
                return false;
            }

            _dbContext.PCs.Remove(pc);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<List<PcResponseDto>> GetAll()
        {
            return await _dbContext.PCs
                .Select(pc => MapPcToResponseDto(pc))
                .ToListAsync();
        }

        public async Task<List<ComponentResponseDto>?> GetAllComponentsByPcId(int pcId)
        {
            var pc = await _dbContext.PCs
                .Include(pc => pc.PCComponents)
                .ThenInclude(pcc => pcc.Component)
                .FirstOrDefaultAsync(pc => pc.Id == pcId);

            if (pc == null)
            {
                return null;
            }

            return pc.PCComponents
                .Select(pcc => new ComponentResponseDto
                {
                    Code = pcc.Component.Code,
                    Name = pcc.Component.Name,
                    Description = pcc.Component.Description,
                    Amount = pcc.Amount
                }).ToList();
        }

        public async Task<PcResponseDto?> Update(int id, RequestPcDto updatedPc)
        {
            var pc = await _dbContext.PCs.FindAsync(id);

            if (pc == null)
            {
                return null;
            }

            pc.Name = updatedPc.Name;
            pc.Weight = updatedPc.Weight;
            pc.Warranty = updatedPc.Warranty;
            pc.CreatedAt = updatedPc.CreatedAt!.Value;
            pc.Stock = updatedPc.Stock;

            await _dbContext.SaveChangesAsync();

            return MapPcToResponseDto(pc);
        }

        private static PC MapDtoToPc(RequestPcDto dto)
        {
            return new PC
            {
                Name = dto.Name,
                Weight = dto.Weight,
                Warranty = dto.Warranty,
                CreatedAt = dto.CreatedAt!.Value,
                Stock = dto.Stock
            };
        }

        private static PcResponseDto MapPcToResponseDto(PC pc)
        {
            return new PcResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            };
        }
    }
}
