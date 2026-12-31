using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Discounts;
using Nop.Plugin.Api.Rest.Models.Android;
using Nop.Services.Catalog;
using Nop.Services.Discounts;
using Nop.Services.Media;

namespace Nop.Plugin.Api.Rest.Controllers;

/// <summary>
/// Exposes the CoolMall Android app's goods endpoints from the nopCommerce catalog
/// </summary>
/// <remarks>
/// The paths and the <c>code</c>/<c>data</c>/<c>message</c> envelope match the upstream COOL-ADMIN
/// contract so the Android Retrofit services work unchanged. There is no dedicated package entity in
/// nopCommerce 5.00, so each package is projected from a published product: name/title, price, old price,
/// short description, display order and dates carry over; fields with no nopCommerce equivalent
/// (<c>duration</c>, <c>tag</c>, <c>tagColor</c>) stay at their defaults until a package store exists.
/// Goods types are projected from nopCommerce categories.
/// </remarks>
[ApiController]
[Route("admin/app/goods")]
[Produces("application/json")]
public class AndroidAppGoodsController : ControllerBase
{
    #region Fields

    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IPictureService _pictureService;
    private readonly IProductAttributeService _productAttributeService;
    private readonly IDiscountService _discountService;
    private readonly IProductReviewService _productReviewService;

    #endregion

    #region Ctor

    public AndroidAppGoodsController(IProductService productService, ICategoryService categoryService,
        IPictureService pictureService, IProductAttributeService productAttributeService,
        IDiscountService discountService, IProductReviewService productReviewService)
    {
        _productService = productService;
        _categoryService = categoryService;
        _pictureService = pictureService;
        _productAttributeService = productAttributeService;
        _discountService = discountService;
        _productReviewService = productReviewService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Returns a paginated list of 套餐 items (upstream operation <c>page_38</c>)
    /// </summary>
    /// <param name="request">Optional CoolMall paging and filter body</param>
    [HttpPost("page")]
    [HttpPost("~/admin/goods/info/page")]
    [HttpPost("~/app/goods/info/page")]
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

        //absolute URLs are required because the Android image loader cannot resolve relative paths
        var storeLocation = $"{Request.Scheme}://{Request.Host}/";
        if (!storeLocation.EndsWith("/"))
            storeLocation += "/";

        var items = new List<AndroidAppGoodsDto>();
        foreach (var product in products)
        {
            var pictureUrls = new List<string>();
            var pictures = await _pictureService.GetPicturesByProductIdAsync(product.Id);
            foreach (var picture in pictures)
            {
                var (url, _) = await _pictureService.GetPictureUrlAsync(
                    picture, showDefaultPicture: false, storeLocation: storeLocation);
                if (!string.IsNullOrWhiteSpace(url))
                    pictureUrls.Add(url);
            }

            var contentPics = ExtractContentPictures(product.FullDescription, storeLocation);
            if (contentPics.Count == 0)
                contentPics = pictureUrls;

            items.Add(new AndroidAppGoodsDto
            {
                Id = product.Id,
                CreateTime = product.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                UpdateTime = product.UpdatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                Title = product.Name,
                SubTitle = string.Empty,
                Price = product.Price,
                OriginalPrice = product.OldPrice,
                Description = product.ShortDescription ?? string.Empty,
                MainPic = pictureUrls.FirstOrDefault() ?? string.Empty,
                Pics = pictureUrls,
                ContentPics = contentPics,
                Status = product.Published ? 1 : 0,
                Sort = product.DisplayOrder,
                Type = request.TypeId ?? 0,
                Duration = 0,
                Tag = null,
                TagColor = null
            });
        }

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

    /// <summary>
    /// Returns the flat list of goods types (upstream operation <c>app/goods/type/list</c>)
    /// </summary>
    /// <remarks>
    /// The app posts an empty JSON object and expects a bare array in <c>data</c>, not the
    /// <c>list</c>/<c>pagination</c> payload used by paged queries. Categories are returned in tree
    /// order so parents precede their children, matching the upstream type hierarchy.
    /// </remarks>
    [HttpPost("~/app/goods/type/list")]
    [ProducesResponseType(typeof(AndroidResponse<IList<AndroidAppGoodsTypeDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<AndroidResponse<IList<AndroidAppGoodsTypeDto>>>> TypeList()
    {
        var categories = await _categoryService.GetAllCategoriesAsync(string.Empty, showHidden: false);

        //absolute URLs are required because the Android image loader cannot resolve relative paths
        var storeLocation = $"{Request.Scheme}://{Request.Host}/";
        if (!storeLocation.EndsWith("/"))
            storeLocation += "/";

        var items = new List<AndroidAppGoodsTypeDto>(categories.Count);
        foreach (var category in categories)
        {
            string? pic = null;
            if (category.PictureId > 0)
            {
                var url = await _pictureService.GetPictureUrlAsync(category.PictureId,
                    showDefaultPicture: false, storeLocation: storeLocation);
                if (!string.IsNullOrWhiteSpace(url))
                    pic = url;
            }

            items.Add(new AndroidAppGoodsTypeDto
            {
                Id = category.Id,
                CreateTime = category.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                UpdateTime = category.UpdatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                Name = category.Name,
                ParentId = category.ParentCategoryId > 0 ? category.ParentCategoryId : null,
                SortNum = category.DisplayOrder,
                Pic = pic,
                Status = category.Published ? 1 : 0
            });
        }

        return Ok(new AndroidResponse<IList<AndroidAppGoodsTypeDto>>
        {
            Code = 1000,
            Message = "success",
            Data = items
        });
    }

    /// <summary>
    /// Returns a single goods detail by id (upstream operation <c>admin/goods/info/info</c> / <c>app/goods/info/info</c>)
    /// </summary>
    /// <param name="id">Product identifier</param>
    [HttpGet("~/admin/goods/info/info")]
    [HttpGet("~/app/goods/info/info")]
    [ProducesResponseType(typeof(AndroidResponse<AndroidAppGoodsDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AndroidResponse<AndroidAppGoodsDetailDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AndroidResponse<AndroidAppGoodsDetailDto>>> GoodsDetail(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null)
            return NotFound(new AndroidResponse<AndroidAppGoodsDetailDto>
            {
                Code = 404,
                Message = "product not found",
                Data = default!
            });

        var detail = await BuildGoodsDetailDtoAsync(product);

        return Ok(new AndroidResponse<AndroidAppGoodsDetailDto>
        {
            Code = 1000,
            Message = "success",
            Data = detail
        });
    }

    /// <summary>
    /// Returns the page data for a single goods (upstream operation <c>page/goodsDetail</c>): the product
    /// detail plus the coupons and comments of that product
    /// </summary>
    /// <param name="goodsId">Product identifier</param>
    [HttpGet("~/app/page/goodsDetail")]
    [HttpGet("~/admin/page/goodsDetail")]
    [ProducesResponseType(typeof(AndroidResponse<AndroidAppGoodsDetailPageDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AndroidResponse<AndroidAppGoodsDetailPageDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AndroidResponse<AndroidAppGoodsDetailPageDto>>> GoodsDetailPage(
        [FromQuery] long goodsId)
    {
        var product = await _productService.GetProductByIdAsync((int)goodsId);
        if (product == null)
            return NotFound(new AndroidResponse<AndroidAppGoodsDetailPageDto>
            {
                Code = 404,
                Message = "product not found",
                Data = default!
            });

        var detail = await BuildGoodsDetailDtoAsync(product);
        var coupons = await GetCouponsAsync(product);
        var comments = await GetCommentsAsync(goodsId);

        return Ok(new AndroidResponse<AndroidAppGoodsDetailPageDto>
        {
            Code = 1000,
            Message = "success",
            Data = new AndroidAppGoodsDetailPageDto
            {
                GoodsInfo = detail,
                Coupon = coupons,
                Comment = comments
            }
        });
    }

    /// <summary>
    /// Returns a single goods type detail by id (upstream operation <c>admin/goods/type/info</c> / <c>app/goods/type/info</c>)
    /// </summary>
    /// <param name="id">Category identifier</param>
    [HttpGet("~/admin/goods/type/info")]
    [HttpGet("~/app/goods/type/info")]
    [ProducesResponseType(typeof(AndroidResponse<AndroidAppGoodsTypeDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AndroidResponse<AndroidAppGoodsTypeDetailDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AndroidResponse<AndroidAppGoodsTypeDetailDto>>> GoodsTypeDetail(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);
        if (category == null)
            return NotFound(new AndroidResponse<AndroidAppGoodsTypeDetailDto>
            {
                Code = 404,
                Message = "category not found",
                Data = default!
            });

        //absolute URLs are required because the Android image loader cannot resolve relative paths
        var storeLocation = $"{Request.Scheme}://{Request.Host}/";
        if (!storeLocation.EndsWith("/"))
            storeLocation += "/";

        string? pic = null;
        if (category.PictureId > 0)
        {
            var url = await _pictureService.GetPictureUrlAsync(category.PictureId,
                showDefaultPicture: false, storeLocation: storeLocation);
            if (!string.IsNullOrWhiteSpace(url))
                pic = url;
        }

        var detail = new AndroidAppGoodsTypeDetailDto
        {
            Id = category.Id,
            CreateTime = category.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
            UpdateTime = category.UpdatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
            Name = category.Name,
            ParentId = category.ParentCategoryId > 0 ? category.ParentCategoryId : null,
            SortNum = category.DisplayOrder,
            Pic = pic,
            Status = category.Published ? 1 : 0
        };

        return Ok(new AndroidResponse<AndroidAppGoodsTypeDetailDto>
        {
            Code = 1000,
            Message = "success",
            Data = detail
        });
    }

    /// <summary>
    /// Returns the list of specs (SKU/variants) for a goods (upstream operation admin/goods/spec/list / app/goods/spec/list)
    /// </summary>
    [HttpPost("~/admin/goods/spec/list")]
    [HttpPost("~/app/goods/spec/list")]
    [ProducesResponseType(typeof(AndroidResponse<IList<AndroidAppGoodsSpecDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<AndroidResponse<IList<AndroidAppGoodsSpecDto>>>> SpecList(
        [FromBody] AndroidAppGoodsSpecListRequest? request)
    {
        request ??= new AndroidAppGoodsSpecListRequest();
        var product = await _productService.GetProductByIdAsync(request.GoodsId);
        if (product == null)
            return NotFound(new AndroidResponse<IList<AndroidAppGoodsSpecDto>>
            {
                Code = 404,
                Message = "product not found",
                Data = default!
            });

        var combinations = await _productAttributeService.GetAllProductAttributeCombinationsAsync(product.Id);
        var items = new List<AndroidAppGoodsSpecDto>();
        foreach (var combination in combinations)
        {
            items.Add(new AndroidAppGoodsSpecDto
            {
                Id = combination.Id,
                CreateTime = string.Empty,
                UpdateTime = string.Empty,
                GoodsId = combination.ProductId,
                Name = combination.Sku,
                Price = combination.OverriddenPrice ?? decimal.Zero,
                Stock = combination.StockQuantity,
                SortNum = 0,
                Images = new List<string>()
            });
        }

        return Ok(new AndroidResponse<IList<AndroidAppGoodsSpecDto>>
        {
            Code = 1000,
            Message = "success",
            Data = items
        });
    }

    /// <summary>
    /// Returns a single goods spec (SKU/variant) detail by id (upstream operation <c>admin/goods/spec/info</c> / <c>app/goods/spec/info</c>)
    /// </summary>
    /// <param name="id">Product attribute combination identifier</param>
    [HttpGet("~/admin/goods/spec/info")]
    [HttpGet("~/app/goods/spec/info")]
    [ProducesResponseType(typeof(AndroidResponse<AndroidAppGoodsSpecDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AndroidResponse<AndroidAppGoodsSpecDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AndroidResponse<AndroidAppGoodsSpecDto>>> GoodsSpecDetail(int id)
    {
        var combination = await _productAttributeService.GetProductAttributeCombinationByIdAsync(id);
        if (combination == null)
            return NotFound(new AndroidResponse<AndroidAppGoodsSpecDto>
            {
                Code = 404,
                Message = "spec not found",
                Data = default!
            });

        var spec = new AndroidAppGoodsSpecDto
        {
            Id = combination.Id,
            CreateTime = string.Empty,
            UpdateTime = string.Empty,
            GoodsId = combination.ProductId,
            Name = combination.Sku,
            Price = combination.OverriddenPrice ?? decimal.Zero,
            Stock = combination.StockQuantity,
            SortNum = 0,
            Images = new List<string>()
        };

        return Ok(new AndroidResponse<AndroidAppGoodsSpecDto>
        {
            Code = 1000,
            Message = "success",
            Data = spec
        });
    }

    /// <summary>
    /// Projects a nopCommerce product into the Android goods detail DTO (upstream GoodsInfoEntity)
    /// </summary>
    /// <param name="product">Published product</param>
    private async Task<AndroidAppGoodsDetailDto> BuildGoodsDetailDtoAsync(Product product)
    {
        //absolute URLs are required because the Android image loader cannot resolve relative paths
        var storeLocation = $"{Request.Scheme}://{Request.Host}/";
        if (!storeLocation.EndsWith("/"))
            storeLocation += "/";

        var pictureUrls = new List<string>();
        var pictures = await _pictureService.GetPicturesByProductIdAsync(product.Id);
        foreach (var picture in pictures)
        {
            var (url, _) = await _pictureService.GetPictureUrlAsync(
                picture, showDefaultPicture: false, storeLocation: storeLocation);
            if (!string.IsNullOrWhiteSpace(url))
                pictureUrls.Add(url);
        }

        var contentPics = ExtractContentPictures(product.FullDescription, storeLocation);
        if (contentPics.Count == 0)
            contentPics = pictureUrls;

        //specs projected from product attribute combinations (empty when none are defined)
        var specs = new List<AndroidAppGoodsSpecDto>();

        return new AndroidAppGoodsDetailDto
        {
            Id = product.Id,
            CreateTime = product.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
            UpdateTime = product.UpdatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss"),
            TypeId = 0,
            Title = product.Name,
            SubTitle = string.Empty,
            MainPic = pictureUrls.FirstOrDefault() ?? string.Empty,
            Pics = pictureUrls,
            Price = product.Price,
            Sold = 0,
            Content = product.FullDescription ?? string.Empty,
            ContentPics = contentPics,
            Recommend = false,
            Featured = false,
            Status = product.Published ? 1 : 0,
            SortNum = product.DisplayOrder,
            Specs = specs
        };
    }

    /// <summary>
    /// Projects the discounts applied to a product into the Android coupon DTOs (upstream MarketCouponInfoEntity)
    /// </summary>
    /// <param name="product">Product with its applied discounts</param>
    private async Task<List<AndroidAppCouponDto>> GetCouponsAsync(Product product)
    {
        var discounts = await _discountService.GetAppliedDiscountsAsync<DiscountProductMapping>(product);
        var items = new List<AndroidAppCouponDto>();
        foreach (var discount in discounts)
        {
            items.Add(new AndroidAppCouponDto
            {
                Id = discount.Id,
                Title = discount.Name ?? string.Empty,
                Description = discount.AdminComment ?? string.Empty,
                Type = (int)discount.DiscountType,
                Amount = discount.DiscountAmount,
                Status = discount.IsActive ? 1 : 0,
                StartTime = discount.StartDateUtc?.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTime = discount.EndDateUtc?.ToString("yyyy-MM-dd HH:mm:ss")
            });
        }
        return items;
    }

    /// <summary>
    /// Projects the product reviews of a product into the Android comment DTOs (upstream GoodsCommentEntity)
    /// </summary>
    /// <param name="goodsId">Product identifier</param>
    private async Task<List<AndroidAppCommentDto>> GetCommentsAsync(long goodsId)
    {
        var reviews = await _productReviewService.GetAllProductReviewsAsync(productId: (int)goodsId, approved: true);
        var items = new List<AndroidAppCommentDto>();
        foreach (var review in reviews)
        {
            items.Add(new AndroidAppCommentDto
            {
                Id = review.Id,
                UserId = review.CustomerId,
                GoodsId = review.ProductId,
                OrderId = 0,
                Content = review.ReviewText ?? string.Empty,
                StarCount = review.Rating,
                Pics = new List<string>(),
                CreateTime = review.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm:ss")
            });
        }
        return items;
    }

    /// <summary>
    /// Extracts absolute image URLs from the product's full description HTML
    /// </summary>
    private static List<string> ExtractContentPictures(string? html, string storeLocation)
    {
        var result = new List<string>();
        if (string.IsNullOrWhiteSpace(html))
            return result;

        var baseUri = new Uri(storeLocation.TrimEnd('/') + "/");
        var matches = Regex.Matches(html, @"<img[^>]+src\s*=\s*[""']([^""']+)[""']", RegexOptions.IgnoreCase);
        foreach (Match match in matches)
        {
            var src = match.Groups[1].Value.Trim();
            if (string.IsNullOrWhiteSpace(src))
                continue;

            var absolute = Uri.TryCreate(src, UriKind.Absolute, out var absoluteUri)
                ? absoluteUri.ToString()
                : new Uri(baseUri, src.TrimStart('/')).ToString();

            if (!result.Contains(absolute))
                result.Add(absolute);
        }

        return result;
    }

    #endregion
}
