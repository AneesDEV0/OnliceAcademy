using Data.Enums;
using Infrastructre.Dtos.Country;
using Infrastructre.Dtos.Place;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Services.MvcServices.Places
{
    public interface IPlacesService
    {
        Task<PagedResultDto<List<PlaceDto>>> GetAllAsync(PagedResultRequestDto<PlaceDto> input);
        Task<CreateEditPlaceDto> GetByIdOrDefaultAsync(int id, PlaceType type);
        Task<OperationResult> CreateAsync(CreateEditPlaceDto input);
        Task<OperationResult> EditAsync(CreateEditPlaceDto input);
        Task<OperationResult> DeleteAsync(int id, PlaceType type);
        Task<List<CountryDto>> GetCountriesAsync();
    }
}
