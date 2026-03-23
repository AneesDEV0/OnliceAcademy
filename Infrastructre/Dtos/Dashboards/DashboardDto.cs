using Infrastructre.Dtos.Course;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Dtos.Dashboards
{
	public class DashboardDto
	{
        public string UserFullName { get; set; }
        public int NumberOfStudents { get; set; }
		public int NumberOfCourses { get; set; }
		public int NumberOfSubscription { get; set; }
		public int NumberOfCategories { get; set; }
        public int NumberOfPendingSubscriptions { get; set; }
        public List<CourseDto> LatestCourses { get; set; } = new();
	}

}

