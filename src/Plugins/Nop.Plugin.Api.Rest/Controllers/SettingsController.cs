using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Configuration;
using Nop.Plugin.Api.Rest.Infrastructure;
using Nop.Plugin.Api.Rest.Models;
using Nop.Services.Configuration;

namespace Nop.Plugin.Api.Rest.Controllers
{
    [ApiController]
    [Route("api/rest/settings")]
    public class SettingsController : ControllerBase
    {
        private readonly ISettingService _settingService;

        public SettingsController(ISettingService settingService)
        {
            _settingService = settingService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<SettingDto>>> GetAll(
            [FromQuery] int pageIndex = 0,
            [FromQuery] int pageSize = PagingHelper.DEFAULT_PAGE_SIZE)
        {
            var settings = await _settingService.GetAllSettingsAsync();
            var index = PagingHelper.NormalizePageIndex(pageIndex);
            var size = PagingHelper.NormalizePageSize(pageSize);
            var page = settings.Skip(index * size).Take(size).ToList();
            var result = new PagedResult<SettingDto>
            {
                PageIndex = index,
                PageSize = size,
                TotalCount = settings.Count,
                Items = page.Select(s => new SettingDto { Name = s.Name, Value = s.Value }).ToList()
            };
            return Ok(result);
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var setting = await _settingService.GetSettingByKeyAsync<string>(name);
            if (setting == null) return NotFound();
            return Ok(new SettingDto { Name = name, Value = setting });
        }
    }
}
