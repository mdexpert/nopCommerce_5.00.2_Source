using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Api.Rest.Infrastructure;
using Nop.Plugin.Api.Rest.Models;
using Nop.Services.Orders;

namespace Nop.Plugin.Api.Rest.Controllers
{
    [ApiController]
    [Route("api/rest/return-requests")]
    public class ReturnRequestsController : ControllerBase
    {
        private readonly IReturnRequestService _returnRequestService;

        public ReturnRequestsController(IReturnRequestService returnRequestService)
        {
            _returnRequestService = returnRequestService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ReturnRequestDto>>> GetAll(
            [FromQuery] int pageIndex = 0,
            [FromQuery] int pageSize = PagingHelper.DEFAULT_PAGE_SIZE)
        {
            var index = PagingHelper.NormalizePageIndex(pageIndex);
            var size = PagingHelper.NormalizePageSize(pageSize);
            var requests = await _returnRequestService.SearchReturnRequestsAsync(pageIndex: index, pageSize: size);
            var result = new PagedResult<ReturnRequestDto>
            {
                PageIndex = requests.PageIndex,
                PageSize = requests.PageSize,
                TotalCount = requests.TotalCount,
                Items = requests.Select(r => new ReturnRequestDto
                {
                    Id = r.Id,
                    OrderItemId = r.OrderItemId,
                    CustomerId = r.CustomerId,
                    StatusId = r.ReturnRequestStatusId,
                    CreatedOnUtc = r.CreatedOnUtc
                }).ToList()
            };
            return Ok(result);
        }
    }
}
