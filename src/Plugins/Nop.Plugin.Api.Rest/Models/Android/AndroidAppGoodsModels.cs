using System.Collections.Generic;
using Newtonsoft.Json;
using SystemTextJsonPropertyName = System.Text.Json.Serialization.JsonPropertyNameAttribute;

namespace Nop.Plugin.Api.Rest.Models.Android;

/// <summary>
/// Represents the response envelope used by the CoolMall Android app for non-paged operations
/// </summary>
public class AndroidResponse<T>
{
    [JsonProperty("code")]
    [SystemTextJsonPropertyName("code")]
    public int Code { get; set; } = 1000;

    [JsonProperty("data")]
    [SystemTextJsonPropertyName("data")]
    public T Data { get; set; } = default!;

    [JsonProperty("message")]
    [SystemTextJsonPropertyName("message")]
    public string Message { get; set; } = "success";
}

/// <summary>
/// Represents the response envelope used by the CoolMall Android app
/// </summary>
public class AndroidPagedResponse<T>
{
    [JsonProperty("code")]
    [SystemTextJsonPropertyName("code")]
    public int Code { get; set; } = 1000;

    [JsonProperty("data")]
    [SystemTextJsonPropertyName("data")]
    public AndroidPageData<T> Data { get; set; } = new();

    [JsonProperty("message")]
    [SystemTextJsonPropertyName("message")]
    public string Message { get; set; } = "success";
}

/// <summary>
/// Represents the paged payload inside an Android app response
/// </summary>
public class AndroidPageData<T>
{
    [JsonProperty("list")]
    [SystemTextJsonPropertyName("list")]
    public IList<T> List { get; set; } = new List<T>();

    [JsonProperty("pagination")]
    [SystemTextJsonPropertyName("pagination")]
    public AndroidPagination Pagination { get; set; } = new();
}

/// <summary>
/// Represents the pagination block used by the Android app
/// </summary>
public class AndroidPagination
{
    [JsonProperty("total")]
    [SystemTextJsonPropertyName("total")]
    public int Total { get; set; }

    [JsonProperty("size")]
    [SystemTextJsonPropertyName("size")]
    public int Size { get; set; }

    [JsonProperty("page")]
    [SystemTextJsonPropertyName("page")]
    public int Page { get; set; }
}

/// <summary>
/// Represents the request body of a CoolMall paginated query
/// </summary>
public class AndroidAppGoodsPageRequest
{
    /// <summary>
    /// Gets or sets the one-based page number
    /// </summary>
    [JsonProperty("page")]
    [SystemTextJsonPropertyName("page")]
    public int Page { get; set; } = 1;

    /// <summary>
    /// Gets or sets the number of items per page
    /// </summary>
    [JsonProperty("size")]
    [SystemTextJsonPropertyName("size")]
    public int Size { get; set; } = 20;

    /// <summary>
    /// Gets or sets an optional keyword matched against product names and descriptions
    /// </summary>
    [JsonProperty("keyWord")]
    [SystemTextJsonPropertyName("keyWord")]
    public string? KeyWord { get; set; }

    /// <summary>
    /// Gets or sets an optional category identifier (the app's <c>typeId</c>)
    /// </summary>
    [JsonProperty("typeId")]
    [SystemTextJsonPropertyName("typeId")]
    public int? TypeId { get; set; }

    /// <summary>
    /// Gets or sets an optional status filter; only published products are ever returned
    /// </summary>
}

public class AndroidAppGoodsSpecListRequest
{
    [JsonProperty("goodsId")]
    [SystemTextJsonPropertyName("goodsId")]
    public int GoodsId { get; set; }
}

/// <summary>
/// Represents a 套餐 (package) item as the CoolMall Android app expects it, projected from a nopCommerce product
/// </summary>
public class AndroidAppGoodsDto
{
    [JsonProperty("id")]
    [SystemTextJsonPropertyName("id")]
    public int Id { get; set; }

    [JsonProperty("createTime")]
    [SystemTextJsonPropertyName("createTime")]
    public string CreateTime { get; set; } = string.Empty;

    [JsonProperty("updateTime")]
    [SystemTextJsonPropertyName("updateTime")]
    public string UpdateTime { get; set; } = string.Empty;

    [JsonProperty("title")]
    [SystemTextJsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("subTitle")]
    [SystemTextJsonPropertyName("subTitle")]
    public string SubTitle { get; set; } = string.Empty;

    [JsonProperty("price")]
    [SystemTextJsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonProperty("originalPrice")]
    [SystemTextJsonPropertyName("originalPrice")]
    public decimal OriginalPrice { get; set; }

    [JsonProperty("description")]
    [SystemTextJsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the main product picture URL
    /// </summary>
    [JsonProperty("mainPic")]
    [SystemTextJsonPropertyName("mainPic")]
    public string MainPic { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the product gallery picture URLs
    /// </summary>
    [JsonProperty("pics")]
    [SystemTextJsonPropertyName("pics")]
    public IList<string> Pics { get; set; } = new List<string>();

    /// <summary>
    /// Gets or sets the product detail picture URLs
    /// </summary>
    [JsonProperty("contentPics")]
    [SystemTextJsonPropertyName("contentPics")]
    public IList<string> ContentPics { get; set; } = new List<string>();

    [JsonProperty("status")]
    [SystemTextJsonPropertyName("status")]
    public int Status { get; set; }

    [JsonProperty("sort")]
    [SystemTextJsonPropertyName("sort")]
    public int Sort { get; set; }

    [JsonProperty("type")]
    [SystemTextJsonPropertyName("type")]
    public int Type { get; set; }

    [JsonProperty("duration")]
    [SystemTextJsonPropertyName("duration")]
    public int Duration { get; set; }

    [JsonProperty("tag")]
    [SystemTextJsonPropertyName("tag")]
    public string? Tag { get; set; }

    [JsonProperty("tagColor")]
    [SystemTextJsonPropertyName("tagColor")]
    public string? TagColor { get; set; }
}

/// <summary>
/// Represents a goods type (category) as the CoolMall Android app expects it, projected from a nopCommerce category
/// </summary>
public class AndroidAppGoodsTypeDto
{
    [JsonProperty("id")]
    [SystemTextJsonPropertyName("id")]
    public int Id { get; set; }

    [JsonProperty("createTime")]
    [SystemTextJsonPropertyName("createTime")]
    public string CreateTime { get; set; } = string.Empty;

    [JsonProperty("updateTime")]
    [SystemTextJsonPropertyName("updateTime")]
    public string UpdateTime { get; set; } = string.Empty;

    [JsonProperty("name")]
    [SystemTextJsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the parent type identifier, null for a root type
    /// </summary>
    [JsonProperty("parentId")]
    [SystemTextJsonPropertyName("parentId")]
    public int? ParentId { get; set; }

    [JsonProperty("sortNum")]
    [SystemTextJsonPropertyName("sortNum")]
    public int SortNum { get; set; }

    /// <summary>
    /// Gets or sets the absolute category picture URL, null when no picture is assigned
    /// </summary>
    [JsonProperty("pic")]
    [SystemTextJsonPropertyName("pic")]
    public string? Pic { get; set; }

    [JsonProperty("status")]
    [SystemTextJsonPropertyName("status")]
    public int Status { get; set; }
}

/// <summary>
/// Represents a goods spec (SKU/variant) as the CoolMall Android app expects it, projected from a nopCommerce product attribute combination
/// </summary>
public class AndroidAppGoodsSpecDto
{
    [JsonProperty("id")]
    [SystemTextJsonPropertyName("id")]
    public int Id { get; set; }

    [JsonProperty("createTime")]
    [SystemTextJsonPropertyName("createTime")]
    public string CreateTime { get; set; } = string.Empty;

    [JsonProperty("updateTime")]
    [SystemTextJsonPropertyName("updateTime")]
    public string UpdateTime { get; set; } = string.Empty;

    [JsonProperty("goodsId")]
    [SystemTextJsonPropertyName("goodsId")]
    public int GoodsId { get; set; }

    [JsonProperty("name")]
    [SystemTextJsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("price")]
    [SystemTextJsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonProperty("stock")]
    [SystemTextJsonPropertyName("stock")]
    public int Stock { get; set; }

    [JsonProperty("sortNum")]
    [SystemTextJsonPropertyName("sortNum")]
    public int SortNum { get; set; }

    [JsonProperty("images")]
    [SystemTextJsonPropertyName("images")]
    public IList<string> Images { get; set; } = new List<string>();
}

/// <summary>
/// Represents a single goods detail as the CoolMall Android app expects it, projected from a nopCommerce product including its specs
/// </summary>
public class AndroidAppGoodsDetailDto
{
    [JsonProperty("id")]
    [SystemTextJsonPropertyName("id")]
    public int Id { get; set; }

    [JsonProperty("createTime")]
    [SystemTextJsonPropertyName("createTime")]
    public string CreateTime { get; set; } = string.Empty;

    [JsonProperty("updateTime")]
    [SystemTextJsonPropertyName("updateTime")]
    public string UpdateTime { get; set; } = string.Empty;

    [JsonProperty("typeId")]
    [SystemTextJsonPropertyName("typeId")]
    public int TypeId { get; set; }

    [JsonProperty("title")]
    [SystemTextJsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("subTitle")]
    [SystemTextJsonPropertyName("subTitle")]
    public string SubTitle { get; set; } = string.Empty;

    [JsonProperty("mainPic")]
    [SystemTextJsonPropertyName("mainPic")]
    public string MainPic { get; set; } = string.Empty;

    [JsonProperty("pics")]
    [SystemTextJsonPropertyName("pics")]
    public IList<string> Pics { get; set; } = new List<string>();

    [JsonProperty("price")]
    [SystemTextJsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonProperty("sold")]
    [SystemTextJsonPropertyName("sold")]
    public int Sold { get; set; }

    [JsonProperty("content")]
    [SystemTextJsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;

    [JsonProperty("contentPics")]
    [SystemTextJsonPropertyName("contentPics")]
    public IList<string> ContentPics { get; set; } = new List<string>();

    [JsonProperty("recommend")]
    [SystemTextJsonPropertyName("recommend")]
    public bool Recommend { get; set; }

    [JsonProperty("featured")]
    [SystemTextJsonPropertyName("featured")]
    public bool Featured { get; set; }

    [JsonProperty("status")]
    [SystemTextJsonPropertyName("status")]
    public int Status { get; set; }

    [JsonProperty("sortNum")]
    [SystemTextJsonPropertyName("sortNum")]
    public int SortNum { get; set; }

    [JsonProperty("specs")]
    [SystemTextJsonPropertyName("specs")]
    public IList<AndroidAppGoodsSpecDto> Specs { get; set; } = new List<AndroidAppGoodsSpecDto>();
}

/// <summary>
/// Represents a single goods type detail as the CoolMall Android app expects it, projected from a nopCommerce category
/// </summary>
public class AndroidAppGoodsTypeDetailDto
{
    [JsonProperty("id")]
    [SystemTextJsonPropertyName("id")]
    public int Id { get; set; }

    [JsonProperty("createTime")]
    [SystemTextJsonPropertyName("createTime")]
    public string CreateTime { get; set; } = string.Empty;

    [JsonProperty("updateTime")]
    [SystemTextJsonPropertyName("updateTime")]
    public string UpdateTime { get; set; } = string.Empty;

    [JsonProperty("name")]
    [SystemTextJsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the parent type identifier, null for a root type
    /// </summary>
    [JsonProperty("parentId")]
    [SystemTextJsonPropertyName("parentId")]
    public int? ParentId { get; set; }

    [JsonProperty("sortNum")]
    [SystemTextJsonPropertyName("sortNum")]
    public int SortNum { get; set; }

    /// <summary>
    /// Gets or sets the absolute category picture URL, null when no picture is assigned
    /// </summary>
    [JsonProperty("pic")]
    [SystemTextJsonPropertyName("pic")]
    public string? Pic { get; set; }

    [JsonProperty("status")]
    [SystemTextJsonPropertyName("status")]
    public int Status { get; set; }
}
