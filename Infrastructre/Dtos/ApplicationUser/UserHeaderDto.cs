using Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Dtos.ApplicationUser
{
    public class UserHeaderDto
    {
        public string FullName { get; set; }
        public Gender? Gender { get; set; }
        public string ProfilePhotoPath { get; set; }

    }
}
