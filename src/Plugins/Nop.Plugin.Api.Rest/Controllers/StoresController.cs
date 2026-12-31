using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Stores;
using Nop.Plugin.Api.Rest.Infrastructure;
using Nop.Plugin.Api.Rest.Models;
using Nop.Services.Stores;

namespace Nop.Plugin.Api.Rest.Controllers
{
    [ApiController]
    [Route("api/rest/stores")]
    public class StoresController : ControllerBase
    {
        private readonly IStoreService _storeService;

        public StoresController(IStoreService storeService)
        {
            _storeService = storeService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<StoreDto>>> GetAll()
        {
            var stores = await _storeService.GetAllStoresAsync();
            var result = new PagedResult<StoreDto>
            {
                PageIndex = 0,
                PageSize = stores.Count,
                TotalCount = stores.Count,
                Items = stores.Select(s => new StoreDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Url = s.Url,
                    Hosts = s.Hosts,
                    DefaultLanguageId = s.DefaultLanguageId,
                    DisplayOrder = s.DisplayOrder
                }).ToList()
            };
            return Ok(result);
        }
    }
}
