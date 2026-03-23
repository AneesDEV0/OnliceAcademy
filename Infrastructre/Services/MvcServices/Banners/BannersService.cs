using AutoMapper;
using Data.DbContext;
using Data.Models;
using Infrastructre.Dtos.Banners;
using Infrastructre.MvcResources;
using Infrastructre.Services.FileService;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace Infrastructre.Services.MvcServices.Banners
{
    public class BannersService : IBannersService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        public BannersService(ApplicationDbContext context, IMapper mapper, IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<PagedResultDto<List<BannerDto>>> GetAllAsync(PagedResultRequestDto<BannerDto> input)
        {
            IQueryable<Banner> banners = _context.Banners
                .AsNoTracking()
                .Where(x => string.IsNullOrEmpty(input.SearchValue.Keyword)
                ? true : x.Title.ToLower().Contains(input.SearchValue.Keyword.ToLower()));

            if (input.SearchValue.IsActive != null)
                banners = banners.Where(x => x.IsActive == input.SearchValue.IsActive);

            // تطبيق الفرز حسب الطلب أو الافتراضي
            if (!string.IsNullOrWhiteSpace(input.SortColumn))
            {
                var sortDirection = string.IsNullOrWhiteSpace(input.SortColumnDirection) ? "asc" : input.SortColumnDirection;
                banners = banners.OrderBy($"{input.SortColumn} {sortDirection}");
            }
            else
            {
                banners = banners.OrderBy(x => x.DateCreated); // ترتيب افتراضي
            }

            return new PagedResultDto<List<BannerDto>>()
            {
                Data = _mapper.Map<List<BannerDto>>(await banners.Skip(input.Skip).Take(input.PageSize).ToListAsync()),
                TotalCount = await banners.CountAsync()
            };
        }

        public async Task<CreateEditBannerDto> GetByIdOrDefaultAsync(int id)
        {
            var banner = await _context.Banners.FindAsync(id);

            if (banner == null)
                return new CreateEditBannerDto();

            return _mapper.Map<CreateEditBannerDto>(banner);
        }

        public async Task<OperationResult> CreateAsync(CreateEditBannerDto input)
        {
            var result = new OperationResult();

            try
            {        
                var banner = _mapper.Map<Banner>(input);

                await _context.Banners.AddAsync(banner);
                await _context.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> EditAsync(CreateEditBannerDto input)
        {
            var result = new OperationResult();

            try
            {
                var existingBanner = await _context.Banners.FindAsync(input.Id);

                if (existingBanner == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                // احتفاظ بالصورة الحالية في حال لم يتم رفع صورة جديدة
                var currentImage = existingBanner.BannerImage;

                _mapper.Map(input, existingBanner);

                if (string.IsNullOrWhiteSpace(input.BannerImage))
                {
                    existingBanner.BannerImage = currentImage;
                }

                _context.Banners.Update(existingBanner);
                await _context.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> ToggleActivationAsync(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner == null)
                return OperationResult.NotFound();

            banner.IsActive = !banner.IsActive;
            await _context.SaveChangesAsync();

            return new OperationResult
            {
                Success = true,
                Message = banner.IsActive ? Global.ActivatedSuccessfully : Global.DeactivatedSuccessfully
            };
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            var result = new OperationResult();

            try
            {
                var banner = await _context.Banners.FindAsync(id);

                if (banner == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                banner.IsDeleted = true;
                banner.IsActive = false;

                if(banner.BannerImage != null)
                {
                    _fileService.DeleteFile(banner.BannerImage);

                    banner.BannerImage = null;
                }

                _context.Banners.Update(banner);
                await _context.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }
    }
}
