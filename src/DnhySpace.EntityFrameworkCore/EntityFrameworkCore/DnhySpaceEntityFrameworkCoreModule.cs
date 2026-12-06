using System;
using DnhySpace.Comments;
using DnhySpace.Deadlines;
using DnhySpace.EntityFrameworkCore.Repositories;
using DnhySpace.Posts;
using DnhySpace.Projects;
using DnhySpace.Schedules;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Uow;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.PostgreSql;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.Modularity;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace DnhySpace.EntityFrameworkCore;

[DependsOn(
    typeof(DnhySpaceDomainModule),
    typeof(AbpIdentityEntityFrameworkCoreModule),
    typeof(AbpOpenIddictEntityFrameworkCoreModule),
    typeof(AbpPermissionManagementEntityFrameworkCoreModule),
    typeof(AbpSettingManagementEntityFrameworkCoreModule),
    typeof(AbpEntityFrameworkCorePostgreSqlModule),
    typeof(AbpBackgroundJobsEntityFrameworkCoreModule),
    typeof(AbpAuditLoggingEntityFrameworkCoreModule),
    typeof(AbpTenantManagementEntityFrameworkCoreModule),
    typeof(AbpFeatureManagementEntityFrameworkCoreModule)
    )]
public class DnhySpaceEntityFrameworkCoreModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        // ABP 的审计/后台任务使用本地时间，这里沿用模板的 legacy 行为。
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        DnhySpaceEfCoreEntityExtensionMappings.Configure();
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<DnhySpaceDbContext>(options =>
        {
                /* Remove "includeAllEntities: true" to create
                 * default repositories only for aggregate roots */
            options.AddDefaultRepositories(includeAllEntities: true);

            options.AddRepository<Post, EfCorePostRepository>();
            options.AddRepository<PostLike, EfCorePostLikeRepository>();
            options.AddRepository<Comment, EfCoreCommentRepository>();
            options.AddRepository<ScheduleItem, EfCoreScheduleItemRepository>();
            options.AddRepository<Deadline, EfCoreDeadlineRepository>();
            options.AddRepository<Project, EfCoreProjectRepository>();
        });

        Configure<AbpDbContextOptions>(options =>
        {
            options.UseNpgsql();
        });

    }
}
