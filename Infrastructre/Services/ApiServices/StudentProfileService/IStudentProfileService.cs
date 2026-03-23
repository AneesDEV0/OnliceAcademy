
using Infrastructre.Dtos.StudentAccount;
using Infrastructre.Shared;

namespace Infrastructre.Services.ApiServices.StudentProfileService
{
    public interface IStudentProfileService
    {
        public Task<Result<StudentProfileDto>> CreateAsync(
            RegisterStudentDto registerStudentDto, int applicationUserId);

        public Task<Result<StudentProfileDto>> GetByUserIdAsync(int applicationUserId);
        
        public Task<int?> GetStudentProfileIdAsync(int applicationUserId);
    }
}
