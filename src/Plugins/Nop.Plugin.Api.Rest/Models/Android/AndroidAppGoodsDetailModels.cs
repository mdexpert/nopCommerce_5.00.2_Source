using System.Collections.Generic;
using Newtonsoft.Json;
using SystemTextJsonPropertyName = System.Text.Json.Serialization.JsonPropertyNameAttribute;

namespace Nop.Plugin.Api.Rest.Models.Android;

/// <summary>
/// Represents a coupon as the CoolMall Android app expects it (upstream MarketCouponInfoEntity)
/// </summary>
public class AndroidAppCouponDto
{
    [JsonProperty("id")]
    [SystemTextJsonPropertyName("id")]
    public int Id { get; set; }

    [JsonProperty("createTime")]
    [SystemTextJsonPropertyName("createTime")]
    public string? CreateTime { get; set; }

    [JsonProperty("updateTime")]
    [SystemTextJsonPropertyName("updateTime")]
    public string? UpdateTime { get; set; }

    [JsonProperty("title")]
    [SystemTextJsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("description")]
    [SystemTextJsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonProperty("type")]
    [SystemTextJsonPropertyName("type")]
    public int Type { get; set; }

    [JsonProperty("amount")]
    [SystemTextJsonPropertyName("amount")]
    public decimal Amount { get; set; }

    [JsonProperty("num")]
    [SystemTextJsonPropertyName("num")]
    public int Num { get; set; }

    [JsonProperty("receivedNum")]
    [SystemTextJsonPropertyName("receivedNum")]
    public int ReceivedNum { get; set; }

    [JsonProperty("startTime")]
    [SystemTextJsonPropertyName("startTime")]
    public string? StartTime { get; set; }

    [JsonProperty("endTime")]
    [SystemTextJsonPropertyName("endTime")]
    public string? EndTime { get; set; }

    [JsonProperty("status")]
    [SystemTextJsonPropertyName("status")]
    public int Status { get; set; }

    [JsonProperty("condition")]
    [SystemTextJsonPropertyName("condition")]
    public AndroidAppConditionDto? Condition { get; set; }
}

/// <summary>
/// Represents the coupon condition (upstream Condition)
/// </summary>
public class AndroidAppConditionDto
{
    [JsonProperty("fullAmount")]
    [SystemTextJsonPropertyName("fullAmount")]
    public double FullAmount { get; set; }
}

/// <summary>
/// Represents a comment as the CoolMall Android app expects it (upstream GoodsCommentEntity)
/// </summary>
public class AndroidAppCommentDto
{
    [JsonProperty("id")]
    [SystemTextJsonPropertyName("id")]
    public int Id { get; set; }

    [JsonProperty("createTime")]
    [SystemTextJsonPropertyName("createTime")]
    public string? CreateTime { get; set; }

    [JsonProperty("updateTime")]
    [SystemTextJsonPropertyName("updateTime")]
    public string? UpdateTime { get; set; }

    [JsonProperty("userId")]
    [SystemTextJsonPropertyName("userId")]
    public long UserId { get; set; }

    [JsonProperty("goodsId")]
    [SystemTextJsonPropertyName("goodsId")]
    public long GoodsId { get; set; }

    [JsonProperty("orderId")]
    [SystemTextJsonPropertyName("orderId")]
    public long OrderId { get; set; }

    [JsonProperty("content")]
    [SystemTextJsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;

    [JsonProperty("starCount")]
    [SystemTextJsonPropertyName("starCount")]
    public int StarCount { get; set; }

    [JsonProperty("pics")]
    [SystemTextJsonPropertyName("pics")]
    public IList<string>? Pics { get; set; }

    [JsonProperty("nickName")]
    [SystemTextJsonPropertyName("nickName")]
    public string? NickName { get; set; }

    [JsonProperty("avatarUrl")]
    [SystemTextJsonPropertyName("avatarUrl")]
    public string? AvatarUrl { get; set; }
}

/// <summary>
/// Represents the data of the <c>page/goodsDetail</c> operation: the product detail plus its coupons and comments
/// </summary>
public class AndroidAppGoodsDetailPageDto
{
    [JsonProperty("goodsInfo")]
    [SystemTextJsonPropertyName("goodsInfo")]
    public AndroidAppGoodsDetailDto GoodsInfo { get; set; } = default!;

    [JsonProperty("coupon")]
    [SystemTextJsonPropertyName("coupon")]
    public IList<AndroidAppCouponDto> Coupon { get; set; } = new List<AndroidAppCouponDto>();

    [JsonProperty("comment")]
    [SystemTextJsonPropertyName("comment")]
    public IList<AndroidAppCommentDto> Comment { get; set; } = new List<AndroidAppCommentDto>();
}
