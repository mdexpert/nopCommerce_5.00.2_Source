using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Discounts;
using Nop.Plugin.Api.Rest.Infrastructure;
using Nop.Plugin.Api.Rest.Models;
using Nop.Services.Discounts;

namespace Nop.Plugin.Api.Rest.Controllers
{
    [ApiController]
    [Route("api/rest/coupons")]
    public class CouponsController : ControllerBase
    {
        private readonly IDiscountService _discountService;

        public CouponsController(IDiscountService discountService)
        {
            _discountService = discountService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<CouponDto>>> GetAll(
            [FromQuery] int pageIndex = 0,
            [FromQuery] int pageSize = PagingHelper.DEFAULT_PAGE_SIZE)
        {
            var discounts = await _discountService.GetAllDiscountsAsync();
            var result = new PagedResult<CouponDto>
            {
                PageIndex = 0,
                PageSize = discounts.Count,
                TotalCount = discounts.Count,
                Items = discounts.Select(d => new CouponDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    CouponCode = d.CouponCode,
                    DiscountType = (int)d.DiscountType,
                    UsePercentage = d.UsePercentage,
                    DiscountPercentage = d.DiscountPercentage,
                    DiscountAmount = d.DiscountAmount,
                    StartDateUtc = d.StartDateUtc,
                    EndDateUtc = d.EndDateUtc,
                    RequiresCouponCode = d.RequiresCouponCode
                }).ToList()
            };
            return Ok(result);
        }
    }
}
