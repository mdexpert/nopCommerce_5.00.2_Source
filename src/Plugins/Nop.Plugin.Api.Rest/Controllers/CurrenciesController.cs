using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Api.Rest.Infrastructure;
using Nop.Plugin.Api.Rest.Models;
using Nop.Services.Directory;

namespace Nop.Plugin.Api.Rest.Controllers
{
    [ApiController]
    [Route("api/rest/currencies")]
    public class CurrenciesController : ControllerBase
    {
        private readonly ICurrencyService _currencyService;

        public CurrenciesController(ICurrencyService currencyService)
        {
            _currencyService = currencyService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<CurrencyDto>>> GetAll()
        {
            var currencies = await _currencyService.GetAllCurrenciesAsync();
            var result = new PagedResult<CurrencyDto>
            {
                PageIndex = 0,
                PageSize = currencies.Count,
                TotalCount = currencies.Count,
                Items = currencies.Select(c => new CurrencyDto
                {
                    Id = c.Id,
                    Code = c.CurrencyCode,
                    Name = c.Name,
                    ExchangeRate = c.Rate,
                    LimitedToStores = c.LimitedToStores,
                    Published = c.Published,
                    DisplayOrder = c.DisplayOrder
                }).ToList()
            };
            return Ok(result);
        }
    }
}
