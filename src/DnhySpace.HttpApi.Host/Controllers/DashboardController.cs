using System.Threading.Tasks;
using DnhySpace.Auth;
using DnhySpace.Dashboard;
using DnhySpace.Dashboard.Dtos;
using DnhySpace.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace DnhySpace.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(DnhySpacePermissions.Owner, AuthenticationSchemes = AdminAuthConstants.Scheme)]
public class DashboardController : AbpControllerBase
{
    private readonly IDashboardAppService _dashboardAppService;

    public DashboardController(IDashboardAppService dashboardAppService)
    {
        _dashboardAppService = dashboardAppService;
    }

    [HttpGet("summary")]
    public Task<DashboardSummaryDto> GetSummaryAsync()
    {
        return _dashboardAppService.GetSummaryAsync();
    }
}
