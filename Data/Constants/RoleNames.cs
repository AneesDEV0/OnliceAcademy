
namespace Data.Constants
{
    public static class RoleNames
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string Student = "Student";
        public const string Teacher = "Teacher";

        public static List<string> All =>
        [
            SuperAdmin,
              Admin,
            Teacher,
            Student
        ];
    }
}
