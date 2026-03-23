using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Services.MvcServices
{
    public class PagedResultDto<T>
    {
        public T Data { get; set; }
        public int TotalCount { get; set; }
    }
}
