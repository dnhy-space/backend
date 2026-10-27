using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DnhySpace.Deadlines.Dtos;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Services;

namespace DnhySpace.Deadlines;

public interface IDeadlineAppService : IApplicationService
{
    [HttpGet("public")]
    Task<List<DeadlineDto>> GetPublicListAsync();

    [HttpGet("public/version")]
    Task<DeadlineVersionDto> GetPublicVersionAsync();

    [HttpGet]
    Task<List<DeadlineDto>> GetListAsync();

    [HttpGet("{id}")]
    Task<DeadlineDto> GetAsync(Guid id);

    [HttpPost]
    Task<DeadlineDto> CreateAsync(CreateUpdateDeadlineInput input);

    [HttpPut("{id}")]
    Task<DeadlineDto> UpdateAsync(Guid id, CreateUpdateDeadlineInput input);

    [HttpDelete("{id}")]
    Task DeleteAsync(Guid id);
}
