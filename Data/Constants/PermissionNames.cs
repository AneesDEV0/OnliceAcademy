
using System.Reflection;

namespace Data.Constants
{
    public static class PermissionNames
    {
        public static class HomePage
        {
            public const string View = "HomePage.View";

            public static List<string> All =>
            [
                View
            ];
        }

        public static class Users
        {
            public const string View = "Users.View";
            public const string Create = "Users.Create";
            public const string Edit = "Users.Edit";
            public const string Delete = "Users.Delete";

            public static List<string> All =>
            [
                View, Create, Edit, Delete
            ];
        }

        public static class UserRoles
        {
            public const string View = "UserRoles.View";
            public const string Create = "UserRoles.Create";
            public const string Edit = "UserRoles.Edit";
            public const string Delete = "UserRoles.Delete";
            public static List<string> All =>
            [
                View, Create, Edit, Delete
            ];
        }

        public static class UsersPermissions
        {
            public const string View = "UsersPermissions.View";
            public const string Edit = "UsersPermissions.Edit";
            public static List<string> All =>
            [
                View, Edit
            ];
        }

        public static class Categories
        {
            public const string View = "Categories.View";
            public const string Create = "Categories.Create";
            public const string Edit = "Categories.Edit";
            public const string Delete = "Categories.Delete";
            public static List<string> All =>
            [
                View, Create, Edit, Delete
            ];
        }

        public static class Courses
        {
            public const string View = "Courses.View";
            public const string Create = "Courses.Create";
            public const string Edit = "Courses.Edit";
            public const string Delete = "Courses.Delete";

            public static List<string> All =>
            [
                View, Create, Edit, Delete
            ];
        }

        public static class Contents
        {
            public const string View = "Contents.View";
            public const string Create = "Contents.Create";
            public const string Edit = "Contents.Edit";
            public const string Delete = "Contents.Delete";
            public const string AuthorizeYoutube = "Contents.AuthorizeYoutube";
            public static List<string> All =>
            [
                View, Create, Edit, Delete, AuthorizeYoutube
            ];
        }

        public static class Students
        {
            public const string View = "Students.View";
            public const string ToggleActivation = "Students.ToggleActivation"; // تفعيل / إلغاء تفعيل الطلاب
            public const string TogglePhoneConfirmation = "Students.TogglePhoneConfirmation"; // تأكيد / إلغاء تأكيد رقم الهاتف
            public const string Delete = "Students.Delete";

            public static List<string> All =>
            [
                View, ToggleActivation, TogglePhoneConfirmation, Delete
            ];
        }

        public static class Teachers
        {
            public const string View = "Teachers.View";
            public const string Create = "Teachers.Create";
            public const string Edit = "Teachers.Edit";
            public const string Delete = "Teachers.Delete";
            public const string ToggleActivation = "Teachers.ToggleActivation"; // تفعيل / إلغاء تفعيل المعلمين

            public static List<string> All =>
            [
                View, Create, Edit, Delete, ToggleActivation
            ];
        }


        public static class Subscriptions
        {
            public const string View = "Subscriptions.View";
            public const string Add = "Subscriptions.Add";
            public const string Activate = "Subscriptions.Activate";
            public const string Cancel = "Subscriptions.Deactivate";
            public const string ConfirmOrRejectTransferProof = "Subscriptions.ConfirmOrRejectTransferProof";

            public static List<string> All =>
            [
                View, Add, Activate, Cancel, ConfirmOrRejectTransferProof
            ];
        }
        
        public static class Banners
        {
            public const string View = "Banners.View";
            public const string Create = "Banners.Create";
            public const string Edit = "Banners.Edit";
            public const string Delete = "Banners.Delete";
            public static List<string> All =>
            [
                View, Create, Edit, Delete
            ];
        }

        public static class Notifications
        {
            public const string View = "Notifications.View";
            public const string Send = "Notifications.Send";
            public static List<string> All =>
            [
                View, Send
            ];
        }

        public static class Places
        {
            public const string View = "Places.View";
            public const string Create = "Places.Create";
            public const string Edit = "Places.Edit";
            public const string Delete = "Places.Delete";
            public static List<string> All =>
            [
                View, Create, Edit, Delete
            ];
        }

        public static class BankAccountInfo
        {
            public const string View = "BankAccountInfo.View";
            public const string Edit = "BankAccountInfo.Edit";

            public static List<string> All =>
            [
                View, Edit
            ];
        }

        public static class AcademyInformation
        {
            public const string View = "AcademyInformation.View";
            public const string Edit = "AcademyInformation.Edit";
            public static List<string> All =>
            [
                View, Edit
            ];
        }

        public static List<string> AllPermissions =>
                typeof(PermissionNames)
                .GetNestedTypes(BindingFlags.Public | BindingFlags.Static)
                .SelectMany(t =>
                    t.GetProperty("All", BindingFlags.Public | BindingFlags.Static)
                     ?.GetValue(null) as IEnumerable<string> ?? Enumerable.Empty<string>()
                )
                .ToList();

        public static List<PermissionGroup> GetGroupedPermissions()
        {
            var groups = typeof(PermissionNames)
                .GetNestedTypes(BindingFlags.Public | BindingFlags.Static)
                .Select(t =>
                {
                    var groupName = t.Name;
                    var allProperty = t.GetProperty("All", BindingFlags.Public | BindingFlags.Static);

                    var permissions = allProperty?.GetValue(null) as IEnumerable<string>;

                    return new PermissionGroup
                    {
                        GroupName = groupName,
                        Permissions = permissions?.ToList() ?? []
                    };
                })
                .ToList();

            return groups;
        }
    }

    public class PermissionGroup
    {
        public string GroupName { get; set; } // e.g., "Users", "Courses"
        public List<string> Permissions { get; set; } = [];
    }
}
