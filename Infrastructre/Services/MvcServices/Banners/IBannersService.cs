
using Infrastructre.Dtos.Banners;

namespace Infrastructre.Services.MvcServices.Banners
{
    public interface IBannersService
    {
        Task<PagedResultDto<List<BannerDto>>> GetAllAsync(PagedResultRequestDto<BannerDto> input);
        
        Task<CreateEditBannerDto> GetByIdOrDefaultAsync(int id);

        Task<OperationResult> CreateAsync(CreateEditBannerDto input);

        Task<OperationResult> EditAsync(CreateEditBannerDto input);
        Task<OperationResult> ToggleActivationAsync(int id);
        Task<OperationResult> DeleteAsync(int id);
    }
}
