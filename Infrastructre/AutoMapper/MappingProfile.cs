using AutoMapper;
using Data.Models;
using Data.Models.IdentityModels;
using Infrastructre.Dtos.ApplicationRole;
using Infrastructre.Dtos.ApplicationUser;
using Infrastructre.Dtos.BankAccountInfo;
using Infrastructre.Dtos.Banners;
using Infrastructre.Dtos.City;
using Infrastructre.Dtos.Content;
using Infrastructre.Dtos.Country;
using Infrastructre.Dtos.Location;
using Infrastructre.Dtos.Notifications;
using Infrastructre.Dtos.Payments;
using Infrastructre.Dtos.PlatformInfo;
using Infrastructre.Dtos.Categories;
using Infrastructre.Dtos.StudentAccount;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Subscriptions;
using Infrastructre.Dtos.Module;
using Infrastructre.Dtos.UserDevice;
using Infrastructre.Dtos.TeacherAccount;

namespace Infrastructre.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<StudentProfile, StudentProfileDto>()
               .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.ApplicationUser.FullName))
               .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.ApplicationUser.PhoneNumber))
               .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.ApplicationUser.IsActive))
               .ForMember(dest => dest.PhoneNumberConfirmed, opt => opt.MapFrom(src => src.ApplicationUser.PhoneNumberConfirmed))
               .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.ApplicationUser.Gender))
               .ForMember(dest => dest.ProfilePhotoPath, opt => opt.MapFrom(src => src.ApplicationUser.ProfilePhotoPath))
               .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<TeacherProfile, TeacherProfileDto>()
               .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.ApplicationUser.FullName))
               .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.ApplicationUser.PhoneNumber))
               .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.ApplicationUser.IsActive))
               .ForMember(dest => dest.PhoneNumberConfirmed, opt => opt.MapFrom(src => src.ApplicationUser.PhoneNumberConfirmed))
               .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.ApplicationUser.Gender))
               .ForMember(dest => dest.ProfilePhotoPath, opt => opt.MapFrom(src => src.ApplicationUser.ProfilePhotoPath))
               .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            // User Dtos
            CreateMap<ApplicationUser, ApplicationUserDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            CreateMap<CreateEditApplicationUserDto, ApplicationUser>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
			CreateMap<ApplicationUser, MyProfileDto>()
		   .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender)) // ربط صريح للجنس من ApplicationUser إلى MyProfileDto
		   .ReverseMap()
		   .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender));

			// Roles Dtos
			CreateMap<ApplicationRole, ApplicationRoleDto>().ReverseMap()
               .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            CreateMap<CreateEditApplicationRoleDto, ApplicationRole>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<StudentProfile, RegisterStudentDto>().ReverseMap()
               .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<TeacherProfile, RegisterTeacherDto>().ReverseMap()
               .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<StudentProfile, UpdateStudentProfileDto>().ReverseMap()
              .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<UpdateTeacherProfileDto, TeacherProfile>().ReverseMap()
              .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<UserDevice, UserDeviceDto>().ReverseMap()
               .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<Location, LocationDto>().ReverseMap()
               .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            // Banners Dtos
            CreateMap<Banner, BannerDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            CreateMap<CreateEditBannerDto, Banner>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            // Categories Dtos
            CreateMap<Category, CategoryDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            CreateMap<Category, LightCategoryDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            CreateMap<CreateEditCategoryDto, Category>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            // Courses Dtos
            CreateMap<Course, CourseDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            CreateMap<Course, LightCourseDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            CreateMap<Course, CreateEditCourseDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            CreateMap<Course, CreateNotificationDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<Course, CourseNameDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            // Modules Dtos
            CreateMap<Module, ModuleDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            CreateMap<Module, LightModuleDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            CreateMap<Module, CreateEditModuleDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            
            CreateMap<Content, ContentDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));
            CreateMap<Content, CreateEditContentDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<PlatformInfo, PlatformInfoDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<Subscription, SubscriptionDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<Subscription, SubscriptionDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<Payment, PaymentDto>()
                .ForMember(dest => dest.Subscription, opt => opt.MapFrom(src => src.Subscription))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<AppNotification, AppNotificationDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<BankAccountInfo, BankAccountInfoDto>().ReverseMap()
               .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<BankAccountInfo, UpdateBankAccountInfoDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<Country, CountryDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

            CreateMap<City, CityDto>().ReverseMap()
                .ForAllMembers(opt => opt.Condition((src, dest, sourceMember) => sourceMember != null));

        }
    }
}
