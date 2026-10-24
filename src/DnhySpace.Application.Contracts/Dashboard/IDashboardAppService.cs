using System.Threading.Tasks;
using DnhySpace.Dashboard.Dtos;
using DnhySpace.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Services;

namespace DnhySpace.Dashboard;

public interface IDashboardAppService : IApplicationService
{
    [HttpGet("summary")]
    Task<DashboardSummaryDto> GetSummaryAsync();
}
