# Plan: Add GoodsDetail, GoodsTypeDetail, GoodsSpecDetail to AndroidAppGoodsController

## Goal
Add the first 3 single-resource endpoints from the upstream COOL-ADMIN contract to `AndroidAppGoodsController`, strictly inside `Plugins\Nop.Plugin.Api.Rest` (per AGENTS.md).

## Endpoints to add

| Endpoint | Upstream path(s) | Method | nopCommerce source | Response DTO |
|----------|-----------------|--------|-------------------|--------------|
| GoodsDetail | `GET /admin/goods/info/info` + `GET /app/goods/info/info` | GET (query `id`) | `IProductService.GetProductByIdAsync(id)` | `AndroidAppGoodsDetailDto` |
| GoodsTypeDetail | `GET /admin/goods/type/info` + `GET /app/goods/type/info` | GET (query `id`) | `ICategoryService.GetCategoryByIdAsync(id)` | `AndroidAppGoodsTypeDetailDto` |
| GoodsSpecDetail | `GET /admin/goods/spec/info` + `GET /app/goods/spec/info` | GET (query `id`) | `IProductAttributeService.GetProductAttributeCombinationByIdAsync(id)` | `AndroidAppGoodsSpecDto` |

All three return `AndroidResponse<T>` envelope (`code: 1000`, `data`, `message`), matching `TypeList()` and `Page()`.

## DTOs to add (Models/Android/AndroidAppGoodsModels.cs)

1. `AndroidAppGoodsDetailDto` — mirrors `GoodsInfoEntity`: id, createTime, updateTime, typeId, title, subTitle, mainPic, pics[], price, sold, content, contentPics[], recommend, featured, status, sortNum, specs[] (each: id, createTime, updateTime, goodsId, name, price, stock, sortNum, images[])
2. `AndroidAppGoodsTypeDetailDto` — mirrors `GoodsTypeEntity`: id, createTime, updateTime, name, parentId, sortNum, pic, status
3. `AndroidAppGoodsSpecDto` — mirrors `GoodsSpecEntity`: id, createTime, updateTime, goodsId, name, price, stock, sortNum, images[]

## Controller changes

- Inject `IProductAttributeService` (ctor already has IProductService, ICategoryService, IPictureService).
- `GoodsDetail(int id)`: fetch product by id, build picture URLs via `_pictureService.GetPictureUrlAsync`, project `specs[]` from product attribute combinations via `IProductAttributeService`.
- `GoodsTypeDetail(int id)`: fetch category by id, build pic URL.
- `GoodsSpecDetail(int id)`: fetch combination by id, project fields.
- Each route: `[HttpGet("info/info")]` + `[HttpGet("~/app/goods/info/info")]` style attribute routing on the existing `[Route("admin/app/goods")]` prefix, plus the `~/app/...` spelling via `~` attribute route (matching existing `Page`/`TypeList` pattern).

## Why first 3 only
- Comments (`/admin/goods/comment/info`) need `IProductReviewService.GetProductReviewByIdAsync` — available but not part of "first 3".
- Search keywords have no `ISearchKeywordService` in nopCommerce 5.00 — not available.
- Scope limit: keep to plugin directory only.

## Validation
- `git status` confirms no `.cs` changes outside `Plugins\Nop.Plugin.Api.Rest`.
- `dotnet build Nop.Plugin.Api.Rest.csproj --no-restore` — no new errors (pre-existing unrelated `Nop.Web` reference errors expected).
