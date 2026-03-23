using Infrastructre.Dtos.Dashboards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Services.MvcServices.Dashboards
{
	public interface IDashboardService
	{
		Task<DashboardDto> GetData();
	}
}
