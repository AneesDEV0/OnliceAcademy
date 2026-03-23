using Infrastructre.Dtos.GeneralMvcDto;

namespace Infrastructre.Dtos.ApplicationRole
{
    public class ApplicationRoleDto : SearchDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
