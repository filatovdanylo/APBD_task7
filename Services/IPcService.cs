using APBD_task7.DTOs;

namespace APBD_task7.Services
{
    public interface IPcService
    {
        Task<List<PcResponseDto>> GetAll();
        Task<List<ComponentResponseDto>?> GetAllComponentsByPcId(int pcId);
        Task<PcResponseDto> Create(RequestPcDto newPc);
        Task<PcResponseDto?> Update(int id, RequestPcDto updatedPc);
        Task<bool> Delete(int id);

    }
}
