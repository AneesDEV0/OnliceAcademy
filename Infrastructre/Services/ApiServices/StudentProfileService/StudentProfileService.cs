using AutoMapper;
using Data.DbContext;
using Data.Models;
using Infrastructre.Dtos.StudentAccount;
using Infrastructre.Shared;
using Infrastructure.ApiResources;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Infrastructre.Services.ApiServices.StudentProfileService
{
    public class StudentProfileService : IStudentProfileService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public StudentProfileService(ApplicationDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<Result<StudentProfileDto>> CreateAsync(
            RegisterStudentDto registerStudentDto, int applicationUserId)
        {
            StudentProfile entity =
            _mapper.Map<StudentProfile>(registerStudentDto);

            entity.ApplicationUserId = applicationUserId;

            City? city = registerStudentDto.CityId != null
                ? await _dbContext.Cities.FindAsync(registerStudentDto.CityId.Value)
                : null;

            entity.CityId = city?.Id;

            await _dbContext.StudentProfiles.AddAsync(entity);

            await _dbContext.SaveChangesAsync();

            var studentProfileDto = _mapper.Map<StudentProfileDto>(entity);

            return Result<StudentProfileDto>.Success(studentProfileDto);
        }

        public async Task<Result<StudentProfileDto>> GetByUserIdAsync(int applicationUserId)
        {
            var studentProfile = await _dbContext.StudentProfiles
                .Include(sp => sp.ApplicationUser)
                .Include(sp => sp.UserDevice)
                .Include(sp => sp.City)
                .ThenInclude(c => c.Country)
                .FirstOrDefaultAsync(sp => sp.ApplicationUserId == applicationUserId);

            if (studentProfile == null)
            {
                return Result<StudentProfileDto>.Fail(
                    ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);
            }

            var studentProfileDto = _mapper.Map<StudentProfileDto>(studentProfile);

            return Result<StudentProfileDto>.Success(studentProfileDto);
        }

        public async Task<int?> GetStudentProfileIdAsync(int applicationUserId)
        {
            var studentProfile = await _dbContext.StudentProfiles
                .FirstOrDefaultAsync(sp => sp.ApplicationUserId == applicationUserId);

            return studentProfile?.Id;
        }
    }
}
