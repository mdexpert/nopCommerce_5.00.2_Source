using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.Api.Rest.Infrastructure;
using Nop.Plugin.Api.Rest.Models;
using Nop.Services.Catalog;

namespace Nop.Plugin.Api.Rest.Controllers
{
    [ApiController]
    [Route("api/rest/product-tags")]
    public class ProductTagsController : ControllerBase
    {
        private readonly IProductTagService _productTagService;

        public ProductTagsController(IProductTagService productTagService)
        {
            _productTagService = productTagService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductTagDto>>> GetAll(
            [FromQuery] string tagName = null,
            [FromQuery] int pageIndex = 0,
            [FromQuery] int pageSize = PagingHelper.DEFAULT_PAGE_SIZE)
        {
            var index = PagingHelper.NormalizePageIndex(pageIndex);
            var size = PagingHelper.NormalizePageSize(pageSize);
            var tags = await _productTagService.GetAllProductTagsAsync(tagName);
            var page = tags.Skip(index * size).Take(size).ToList();
            var result = new PagedResult<ProductTagDto>
            {
                PageIndex = index,
                PageSize = size,
                TotalCount = tags.Count,
                Items = page.Select(t => new ProductTagDto { Id = t.Id, TagName = t.Name }).ToList()
            };
            return Ok(result);
        }
    }
}
