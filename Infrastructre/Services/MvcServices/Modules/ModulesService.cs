using AutoMapper;
using Data.DbContext;
using Data.Models;
using Infrastructre.Dtos.Module;
using Infrastructre.MvcResources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Infrastructre.Dtos.Course;
using Microsoft.EntityFrameworkCore;
using Infrastructre.Extensions;

namespace Infrastructre.Services.MvcServices.Modules
{
    public class ModulesService : IModulesService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public ModulesService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PagedResultDto<List<ModuleDto>>> GetAllByCourseIdAsync(PagedResultRequestDto<ModuleDto> input)
        {
            string keyword = input.SearchValue.Keyword?.Trim().ToLower();

            IQueryable<Module> modules = _context.Modules
                .AsNoTracking()
                .Where(u => u.CourseId == input.SearchValue.CourseId)
                .WhereIf(input.SearchValue.IsActive != null, x => x.IsActive == input.SearchValue.IsActive)
                .WhereIf(!string.IsNullOrWhiteSpace(keyword), u =>
                    u.ModuleTitle.ToLower().Contains(keyword)
                );

            // تطبيق الفرز حسب الطلب أو الافتراضي
            if (!string.IsNullOrWhiteSpace(input.SortColumn))
            {
                var sortDirection = string.IsNullOrWhiteSpace(input.SortColumnDirection) ? "asc" : input.SortColumnDirection;
                modules = modules.OrderBy($"{input.SortColumn} {sortDirection}");
            }
            else
            {
                modules = modules.OrderBy(x => x.ModuleOrder);
            }

            return new PagedResultDto<List<ModuleDto>>()
            {
                Data = _mapper.Map<List<ModuleDto>>(await modules.Skip(input.Skip).Take(input.PageSize).ToListAsync()),
                TotalCount = await modules.CountAsync()
            };
        }


        public async Task<CreateEditModuleDto> GetByIdOrDefaultAsync(int id)
        {
            var module = await _context.Modules.FindAsync(id);
            return module == null ? new CreateEditModuleDto() : _mapper.Map<CreateEditModuleDto>(module);
        }

        public async Task<OperationResult> CreateAsync(CreateEditModuleDto input)
        {
            var result = new OperationResult();

            try
            {
                if (input.ModuleOrder.HasValue)
                {
                    if (await IsOrderUsedAsync(input.ModuleOrder.Value, input.CourseId))
                    {
                        result.Message = Global.OrderAlreadyUsed;
                        return result;
                    }
                }
                else
                {
                    input.ModuleOrder = await GetNextOrderAsync(input.CourseId);
                }

                var module = _mapper.Map<Module>(input);
                await _context.Modules.AddAsync(module);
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

        public async Task<OperationResult> EditAsync(CreateEditModuleDto input)
        {
            var result = new OperationResult();

            try
            {
                var existingModule = await _context.Modules.FindAsync(input.Id);
                if (existingModule == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                if (input.ModuleOrder.HasValue && input.ModuleOrder != existingModule.ModuleOrder)
                {
                    if (await IsOrderUsedAsync(input.ModuleOrder.Value, input.CourseId, input.Id))
                    {
                        result.Message = Global.OrderAlreadyUsed;
                        return result;
                    }
                }

                _mapper.Map(input, existingModule);
                _context.Modules.Update(existingModule);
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
            var module = await _context.Modules.FindAsync(id);
            if (module == null)
                return OperationResult.NotFound();

            module.IsActive = !module.IsActive;
            await _context.SaveChangesAsync();

            return new OperationResult
            {
                Success = true,
                Message = module.IsActive ? Global.ActivatedSuccessfully : Global.DeactivatedSuccessfully
            };
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            var result = new OperationResult();
            try
            {
                var module = await _context.Modules
                    .Include(s => s.Contents)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (module == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                if (module.Contents.Any())
                {
                    result.Message = Global.CannotDeleteModuleWithContents;
                    return result;
                }

                module.IsDeleted = true;
                _context.Modules.Update(module);
                await _context.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        private async Task<int> GetNextOrderAsync(int courseId)
        {
            var maxOrder = await _context.Modules
                .Where(u => u.CourseId == courseId && !u.IsDeleted)
                .MaxAsync(u => (int?)u.ModuleOrder) ?? 0;

            return maxOrder + 1;
        }

        private async Task<bool> IsOrderUsedAsync(int order, int courseId, int? excludeId = null)
        {
            return await _context.Modules
                .AnyAsync(u =>
                    u.ModuleOrder == order &&
                    u.CourseId == courseId &&
                    !u.IsDeleted &&
                    (!excludeId.HasValue || u.Id != excludeId.Value));
        }

    }
}
