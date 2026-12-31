using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.Api.Rest.Infrastructure;
using Nop.Plugin.Api.Rest.Mappings;
using Nop.Plugin.Api.Rest.Models;
using Nop.Plugin.Api.Rest.Models.Requests;
using Nop.Services.Catalog;
using Nop.Services.Localization;

namespace Nop.Plugin.Api.Rest.Controllers
{
    [ApiController]
    [Route("api/rest/products/{productId:int}/reviews")]
    public class ProductReviewsController : ControllerBase
    {
        private readonly IProductReviewService _productReviewService;
        private readonly IProductService _productService;
        private readonly ILocalizationService _localizationService;

        public ProductReviewsController(IProductReviewService productReviewService, IProductService productService,
            ILocalizationService localizationService)
        {
            _productReviewService = productReviewService;
            _productService = productService;
            _localizationService = localizationService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductReviewDto>>> GetAll(int productId,
            [FromQuery] int pageIndex = 0,
            [FromQuery] int pageSize = PagingHelper.DEFAULT_PAGE_SIZE)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null || product.Deleted) return NotFound();

            var index = PagingHelper.NormalizePageIndex(pageIndex);
            var size = PagingHelper.NormalizePageSize(pageSize);

            var reviews = await _productReviewService.GetAllProductReviewsAsync(productId: productId, approved: true,
                pageIndex: index, pageSize: size);

            var result = new PagedResult<ProductReviewDto>
            {
                PageIndex = reviews.PageIndex,
                PageSize = reviews.PageSize,
                TotalCount = reviews.TotalCount,
                Items = reviews.Select(r => r.ToDto()).ToList()
            };
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post(int productId, [FromBody] CreateProductReviewRequest request)
        {
            if (request == null) return BadRequest();
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null || product.Deleted) return NotFound();

            var review = new ProductReview
            {
                ProductId = productId,
                CustomerId = request.CustomerId,
                Title = request.Title ?? string.Empty,
                ReviewText = request.ReviewText ?? string.Empty,
                Rating = request.Rating,
                IsApproved = false,
                CreatedOnUtc = DateTime.UtcNow
            };
            await _productReviewService.InsertProductReviewAsync(review);
            return CreatedAtAction(nameof(GetById), new { productId, id = review.Id }, review.ToDto());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int productId, int id)
        {
            var review = await _productReviewService.GetProductReviewByIdAsync(id);
            if (review == null || review.ProductId != productId) return NotFound();
            return Ok(review.ToDto());
        }
    }
}
