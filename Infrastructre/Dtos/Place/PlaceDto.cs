using Data.Enums;
using Infrastructre.Dtos.GeneralMvcDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Dtos.Place
{
    public class PlaceDto : SearchDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public PlaceType? Type { get; set; }
        public int? CountryId { get; set; }
        public string CountryName { get; set; }
    }
}
