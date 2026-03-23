using Data.Enums;
using Infrastructre.Dtos.Content;
using Infrastructre.Dtos.Categories;
using Infrastructre.Dtos.Module;

namespace WebApp.ViewModel.Content
{
    public class CreateEditContentVM
    {
        public CreateEditContentDto Content { get; set; }

        public List<LightCategoryDto> Categories { get; set; }
        public List<ModuleDto> Modules { get; set; }
        public bool IsCourseContext { get; set; }
        public int? SelectedCourseId => Content?.CourseId;
        public int? SelectedCategoryId => Content?.Course?.CategoryId;
        public int? SelectedModuleId => Content?.ModuleId;

        public required bool IsYouTubeUploadServiceOk { get; set; }
    }
}
