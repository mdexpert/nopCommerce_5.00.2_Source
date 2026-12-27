using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.Api.Rest.Models.Android;
using Nop.Services.Catalog;

namespace Nop.Plugin.Api.Rest.Controllers;

/// <summary>
/// Exposes the CoolMall Android app's 套餐 (package) endpoints from the nopCommerce catalog
/// </summary>
/// <remarks>
/// The paths and the <c>code</c>/<c>data</c>/<c>message</c> envelope match the upstream COOL-ADMIN
/// contract so the Android Retrofit services work unchanged. There is no dedicated package entity in
/// nopCommerce 5.00, so each item is projected from a published product: name/title, price, old price,
/// short description, display order and dates carry over; fields with no nopCommerce equivalent
/// (<c>duration</c>, <c>tag</c>, <c>tagColor</c>) stay at their defaults until a package store exists.
/// </remarks>
[ApiController]
[Route("admin/app/goods")]
[Produces("application/json")]
public class AndroidAppGoodsController : ControllerBase
{
    #region Fields

    private readonly IProductService _productService;

    #endregion

    #region Ctor

    public AndroidAppGoodsController(IProductService productService)
    {
        _productService = productService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Returns a paginated list of 套餐 items (upstream operation <c>page_38</c>)
    /// </summary>
    /// <param name="request">Optional CoolMall paging and filter body</param>
    [HttpPost("page")]
    [ProducesResponseType(typeof(AndroidPagedResponse<AndroidAppGoodsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<AndroidPagedResponse<AndroidAppGoodsDto>>> Page(
        [FromBody] AndroidAppGoodsPageRequest? request)
    {
        request ??= new AndroidAppGoodsPageRequest();

        //the Android app sends a one-based page, while nopCommerce uses a zero-based index
        var page = request.Page > 0 ? request.Page : 1;
        var size = request.Size > 0 ? Math.Min(request.Size, 200) : 20;
        var keyword = string.IsNullOrWhiteSpace(request.KeyWord) ? null : request.KeyWord.Trim();

        var products = await _productService.SearchProductsAsync(
            pageIndex: page - 1,
            pageSize: size,
            categoryIds: request.TypeId is > 0 ? new List<int> { request.TypeId.Value } : null,
            keywords: keyword,
            searchDescriptions: true,
            visibleIndividuallyOnly: true,
            showHidden: false,
            overridePublished: true);

        var items = products.Select(product => new AndroidAppGoodsDto
        {
            Id = product.Id,
            CreateTime = product.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
            UpdateTime = product.UpdatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
            Title = product.Name,
            SubTitle = string.Empty,
            Price = product.Price,
            OriginalPrice = product.OldPrice,
            Description = product.ShortDescription ?? string.Empty,
            Status = product.Published ? 1 : 0,
            Sort = product.DisplayOrder,
            Type = request.TypeId ?? 0,
            Duration = 0,
            Tag = null,
            TagColor = null
        }).ToList();

        return Ok(new AndroidPagedResponse<AndroidAppGoodsDto>
        {
            Code = 1000,
            Message = "success",
            Data = new AndroidPageData<AndroidAppGoodsDto>
            {
                List = items,
                Pagination = new AndroidPagination
                {
                    Total = products.TotalCount,
                    Size = size,
                    Page = page
                }
            }
        });
    }

    #endregion
}
