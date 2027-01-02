# Plan: Add /app/goods/spec/list endpoint

## Goal
Add the missing CoolMall Android app endpoint `POST /app/goods/spec/list` (and `admin/goods/spec/list`) to `AndroidAppGoodsController`, returning all specs (product attribute combinations) for a given goods id.

## Implementation
1. Add request model `AndroidAppGoodsSpecListRequest` with `GoodsId` (int) property (CoolMall posts `{ "goodsId": n }`).
2. Add action `SpecList` to `AndroidAppGoodsController`:
   - Route: `[HttpPost("~/app/goods/spec/list")]` and `[HttpPost("~/admin/goods/spec/list")]`.
   - Read goodsId from body; load product; if null return 404 envelope.
   - Get combinations via `_productAttributeService.GetProductAttributeCombinationsByProductIdAsync(productId)`.
   - Project each to `AndroidAppGoodsSpecDto` (reuse GoodsSpecDetail projection).
   - Return `AndroidResponse<IList<AndroidAppGoodsSpecDto>>` with code 1000.
3. Register no new services (IProductAttributeService already injected).
4. Update Swagger Android doc inclusion unchanged.

## Validation
- Build plugin.
- Curl POST /app/goods/spec/list with {"goodsId":1}.
