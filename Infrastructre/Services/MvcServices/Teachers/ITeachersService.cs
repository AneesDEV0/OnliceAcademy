using Infrastructre.Dtos.TeacherAccount;
using Infrastructre.Shared;

namespace Infrastructre.Services.MvcServices.Teachers
{
    public interface ITeachersService
    {
        Task<Result<RegisterTeacherResponseDto>> RegisterTeacherAsync(RegisterTeacherDto registerTeacherDto);
        Task<PagedResultDto<List<TeacherProfileDto>>> GetAllTeachersAsync
            (PagedResultRequestDto<TeacherProfileDto> input);
        Task<TeacherProfileDto?> GetTeacherDetailsAsync(int id);
        Task<Result<TeacherProfileDto>> UpdateTeacherProfileAsync
            (int teacherId, UpdateTeacherProfileDto updateDto);
        Task<OperationResult> DeleteTeacherAsync(int id);
        Task<OperationResult> ToggleTeacherActivationAsync(int id);
    }
}