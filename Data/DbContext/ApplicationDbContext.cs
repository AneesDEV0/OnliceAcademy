using Data.Models;
using Data.Models.IdentityModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Data.DbContext
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            SetupEntityRelationships(builder);

            SetupQueryFilters(builder);


        }

      
        public DbSet<Permission> Permissions { get; set; }

        public DbSet<RolePermission> RolePermissions { get; set; }

        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<TeacherProfile> TeacherProfiles { get; set; }

        public DbSet<UserDevice> UserDevices { get; set; }

        public DbSet<Location> Locations { get; set; }

        public DbSet<OtpCode> OtpCodes { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Module> Modules { get; set; }

        public DbSet<Content> Contents { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Banner> Banners { get; set; }

        public DbSet<PlatformInfo> PlatformInfo { get; set; }

        public DbSet<BankAccountInfo> BankAccountInfo { get; set; }

        public DbSet<Subscription> Subscriptions { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<AppNotification> AppNotifications { get; set; }

        public DbSet<StudentContentProgress> StudentContentProgresses { get; set; }

        public DbSet<GoogleAuthToken> GoogleAuthTokens { get; set; }

        public DbSet<Country> Countries { get; set; }

        public DbSet<City> Cities { get; set; }
        public DbSet<Wallet> Wallet { get; set; }
        public DbSet<WalletTransaction> WalletTransaction { get; set; }
        public DbSet<WithdrawalRequest> WithdrawalRequest { get; set; }
        public DbSet<CourseReview> CourseReview { get; set; }




        private static void SetupEntityRelationships(ModelBuilder builder)
        {
            foreach (var relationship in builder.Model.GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // جدول الربط بين الأدوار والصلاحيات
            builder.Entity<RolePermission>()
                .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            builder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId);

            builder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId);

            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.PhoneNumber)
                .IsUnique();

            builder.Entity<ApplicationUser>()
                .HasOne(a => a.StudentProfile)
                .WithOne(s => s.ApplicationUser)
                .HasForeignKey<ApplicationUser>(a => a.StudentProfileId)
                .IsRequired(false);

            builder.Entity<ApplicationUser>()
                .HasOne(a => a.TeacherProfile)
                .WithOne(t => t.ApplicationUser)
                .HasForeignKey<TeacherProfile>(t => t.ApplicationUserId)
                .IsRequired(false);

            builder.Entity<Course>()
                .HasOne(c => c.TeacherProfile)
                .WithMany(t => t.Courses)
                .HasForeignKey(c => c.TeacherProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TeacherProfile>()
                .HasOne(t => t.City)
                .WithMany(c => c.TeacherProfiles)
                .HasForeignKey(t => t.CityId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<TeacherProfile>()
                .HasMany(t => t.AppNotifications)
                .WithOne(an => an.TeacherProfile)
                .HasForeignKey(an => an.TeacherProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<StudentProfile>()
                .HasOne(s => s.ApplicationUser)
                .WithOne(a => a.StudentProfile)
                .HasForeignKey<StudentProfile>(s => s.ApplicationUserId)
                .IsRequired(false);

            builder.Entity<Location>()
                .HasOne(loc => loc.StudentProfile)
                .WithMany(sp => sp.Locations)
                .HasForeignKey(loc => loc.StudentProfileId);

            builder.Entity<StudentProfile>()
                .HasOne(sp => sp.UserDevice)
                .WithOne(ud => ud.StudentProfile)
                .HasForeignKey<UserDevice>(ud => ud.StudentProfileId);

            builder.Entity<OtpCode>()
                .HasIndex(p => p.PhoneNumber);

            builder.Entity<OtpCode>()
             .HasIndex(p => p.OtpCodeVerifyType);

            builder.Entity<Course>(entity =>
            {
                entity.HasOne(s => s.Category)
                .WithMany(st => st.Courses)
                .HasForeignKey(s => s.CategoryId);

                entity.HasIndex(s => s.Name);

                entity.Property(s => s.Price)
                   .HasColumnType("decimal(10,2)");
            });  

            builder.Entity<Module>()
               .HasOne(u => u.Course)
               .WithMany(s => s.Modules)
               .HasForeignKey(u => u.CourseId);

            builder.Entity<Content>()
               .HasOne(c => c.Module)
               .WithMany(u => u.Contents)
               .HasForeignKey(c => c.ModuleId);

            builder.Entity<PlatformInfo>()
                .HasData(new PlatformInfo
                {
                    Id = 1, // Fix the primary key to always be 1
                    TermsAndConditions = "",
                    AboutUs = "",
                    ContactUs = "",
                    WhatsAppSupport = "",
                    FacebookLink = "",
                    InstagramLink = "",
                    TelegramLink = "",
                    YouTubeChannelLink = "",
                    LastUpdated = DateTime.UtcNow,
                });

            builder.Entity<BankAccountInfo>()
                .HasData(new BankAccountInfo
                {
                    Id = 1, // Fix the primary key to always be 1
                    BankName = "",
                    AccountNumber = "",
                    AccountHolderName = "",
                    AccountPhoneNumber = "",
                    IBAN = "",
                });

            builder.Entity<Subscription>(entity =>
            {
                entity.HasIndex(s => new { s.StudentProfileId, s.CourseId }).IsUnique();

                entity.HasOne(s => s.StudentProfile)
                      .WithMany(sp => sp.Subscriptions)
                      .HasForeignKey(s => s.StudentProfileId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(s => s.Course)
                      .WithMany(s => s.Subscriptions)
                      .HasForeignKey(s => s.CourseId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Payment>(entity =>
            {
                entity.HasOne(p => p.Subscription)
                      .WithMany(s => s.Payments)
                      .HasForeignKey(p => p.SubscriptionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(p => p.Amount)
                      .HasColumnType("decimal(10,2)");

                entity.HasIndex(p => p.GatewayReference);
            });

            builder.Entity<StudentContentProgress>(entity =>
            {
                entity.HasKey(p => new { p.StudentProfileId, p.ContentId });
            
                entity.HasOne(p => p.StudentProfile)
                .WithMany()
                .HasForeignKey(p => p.StudentProfileId);

                entity.HasOne(p => p.Content)
                .WithMany(c => c.StudentContentProgresses)
                .HasForeignKey(p => p.ContentId);
            });

            builder.Entity<City>()
                .HasOne(c => c.Country)
                .WithMany(c => c.Cities)
                .HasForeignKey(c => c.CountryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<StudentProfile>()
                .HasOne(s => s.City)
                .WithMany(c => c.StudentProfiles)
                .HasForeignKey(s => s.CityId)
                .OnDelete(DeleteBehavior.SetNull);

            // Wallet , TeacherProfile (one - one)
            builder.Entity<TeacherProfile>()
                .HasOne(tp => tp.Wallet)
                .WithOne(w => w.Teacher)
                .HasForeignKey<Wallet>(w => w.TeacherId);

            //Wallet , WalletTransaction (one - many) 
            builder.Entity<Wallet>()
                .HasMany(w => w.Transactions)
                .WithOne(t => t.Wallet)
                .HasForeignKey(t => t.WalletId);

            // TeacherProfile , WithdrawalRequest (one - many)
            builder.Entity<WithdrawalRequest>()
                .HasOne(wr => wr.TeacherProfile)
                .WithMany(tp => tp.WithdrawalRequests) 
                .HasForeignKey(wr => wr.TeacherProfileId);
            //CourseReview , Course (one - many)
            builder.Entity<CourseReview>()
                .HasOne(cr => cr.Course)
                .WithMany(c => c.Reviews)  
                .HasForeignKey(cr => cr.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
            //CourseReview , StudentProfile (one - many)

            builder.Entity<CourseReview>()
                .HasOne(cr => cr.StudentProfile)
                .WithMany(sp => sp.CourseReviews) 
                .HasForeignKey(cr => cr.StudentProfileId)
                .OnDelete(DeleteBehavior.Cascade);

        }

        private static void SetupQueryFilters(ModelBuilder builder)
        {
            builder.Entity<ApplicationUser>().HasQueryFilter(x => !x.IsDeleted);

            builder.Entity<StudentProfile>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<AppNotification>().HasQueryFilter(x => !x.StudentProfile.IsDeleted);
            builder.Entity<UserDevice>().HasQueryFilter(x => !x.StudentProfile.IsDeleted);
            builder.Entity<Location>().HasQueryFilter(x => !x.IsDeleted);

            builder.Entity<Category>().HasQueryFilter(x => !x.IsDeleted);

            builder.Entity<Course>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Module>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Content>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<StudentContentProgress>().HasQueryFilter(x => !x.Content.IsDeleted);

            builder.Entity<Banner>().HasQueryFilter(x => !x.IsDeleted);

            builder.Entity<Subscription>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<Payment>().HasQueryFilter(x => !x.IsDeleted && !x.Subscription.IsDeleted);

            builder.Entity<TeacherProfile>().HasQueryFilter(x => !x.IsDeleted);
            builder.Entity<AppNotification>().HasQueryFilter(x => !x.TeacherProfile.IsDeleted);

        }

    }
}
