using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Common;
using Nop.Plugin.Api.Rest.Infrastructure;
using Nop.Plugin.Api.Rest.Models;
using Nop.Services.Common;

namespace Nop.Plugin.Api.Rest.Controllers
{
    [ApiController]
    [Route("api/rest/search-terms")]
    public class SearchTermsController : ControllerBase
    {
        private readonly ISearchTermService _searchTermService;

        public SearchTermsController(ISearchTermService searchTermService)
        {
            _searchTermService = searchTermService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<SearchTermDto>>> GetStats(
            [FromQuery] int pageIndex = 0,
            [FromQuery] int pageSize = PagingHelper.DEFAULT_PAGE_SIZE)
        {
            var index = PagingHelper.NormalizePageIndex(pageIndex);
            var size = PagingHelper.NormalizePageSize(pageSize);
            var stats = await _searchTermService.GetStatsAsync(pageIndex: index, pageSize: size);
            var result = new PagedResult<SearchTermDto>
            {
                PageIndex = stats.PageIndex,
                PageSize = stats.PageSize,
                TotalCount = stats.TotalCount,
                Items = stats.Select(s => new SearchTermDto { Keyword = s.Keyword, Count = s.Count }).ToList()
            };
            return Ok(result);
        }
    }
}
