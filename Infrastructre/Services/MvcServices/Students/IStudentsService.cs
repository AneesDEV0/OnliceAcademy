using Infrastructre.Dtos.City;
using Infrastructre.Dtos.Country;
using Infrastructre.Dtos.StudentAccount;
using Infrastructre.Dtos.Course;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Services.MvcServices.Students
{
    public interface IStudentsService
    {
        Task<PagedResultDto<List<StudentProfileDto>>> GetAllStudentsAsync(PagedResultRequestDto<StudentProfileDto> input);
        Task<StudentProfileDto?> GetStudentDetailsAsync(int id);
        Task<OperationResult> ToggleActivationAsync(int id);
        Task<OperationResult> TogglePhoneConfirmationAsync(int id);
        Task<OperationResult> DeleteAsync(int id);
        Task<List<CourseNameDto>> GetAvailableCoursesForStudentAsync(int studentId);
        Task<OperationResult> AssignSubscriptionAsync(int studentId, int courseId);
        Task<List<CountryDto>> GetCountriesAsync();
        Task<List<CityDto>> GetCitiesAsync();
    }
}
