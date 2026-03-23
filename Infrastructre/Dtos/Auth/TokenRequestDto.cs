
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.Auth
{
    public class TokenRequestDto
    {
        [Required]
        public string AccessToken { get; set; }

        [Required]
        public string RefreshToken { get; set; }
    }
}
