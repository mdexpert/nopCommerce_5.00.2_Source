# Plan: Fix out-of-scope .cs changes + restore correct image URLs in Plugins\Nop.Plugin.Api.Rest

## Goal
Comply with `AGENTS.md` (changes strictly limited to `Plugins\Nop.Plugin.Api.Rest`) while ensuring Android app image URLs are correctly formatted (`http://localhost:59580/images/thumbs/...`, NOT `http://localhost:59580images/thumbs/...`).

## Problem
- Core files `src/Libraries/Nop.Services/Media/PictureService.cs` (`GetImagesPathUrlAsync`) and `ThumbService.cs` (`GetThumbUrlAsync`) build URLs as `storeLocation + "images/..."`. They require `storeLocation` to end with `/`; otherwise URLs come out malformed (`...59580images/...`).
- Those core trailing-slash guards were reverted (out-of-scope per AGENTS.md).
- The plugin controller normalizes `storeLocation` to end with `/` before calling `GetPictureUrlAsync`, but the running build still produces malformed URLs — likely the controller edit was not rebuilt/redeployed, or another call path bypasses the normalization.

## Constraints
- NO source changes outside `Plugins\Nop.Plugin.Api.Rest` (AGENTS.md).
- `PictureService`/`ThumbService` live in `Nop.Services` assembly (core DI); cannot replace from plugin. Trailing-slash must be guaranteed at the plugin call site.

## Tasks
1. Verify `PictureService.cs` and `ThumbService.cs` are fully reverted (no diff vs HEAD) — confirms no out-of-scope source changes.
2. Verify `AndroidAppGoodsController.cs` sets `storeLocation = $"{Request.Scheme}://{Request.Host}/";` (trailing slash) in BOTH `Page()` and `TypeList()` before each `_pictureService.GetPictureUrlAsync(...)` call.
3. Add defensive normalization: ensure `storeLocation` ends with `/` immediately before each `GetPictureUrlAsync` call (e.g. `if (!storeLocation.EndsWith("/")) storeLocation += "/";`), so any future refactor that drops the literal `/` still produces correct URLs.
4. Rebuild `Nop.Plugin.Api.Rest` cleanly.
5. Validate runtime image URLs contain `/` between host and `images` (e.g. `http://localhost:59580/images/thumbs/0000020_build-your-own-computer.jpeg`).

## Validation
- `git diff --stat` shows `PictureService.cs`/`ThumbService.cs` with NO changes; only plugin files under `src/Plugins/Nop.Plugin.Api.Rest/` plus `AGENTS.md`/`rest-api.me` changed.
- `dotnet build` on the plugin project has no errors in edited files (pre-existing `Nop.Web` reference errors in unrelated StoreCatalog/StoreProducts files are expected and out of scope).
- Confirmed image URL format includes `.../images/thumbs/...` (slash present).

## Open question
None — the fix is entirely in-plugin (controller-side storeLocation normalization). If URLs are still malformed after rebuild, the next suspect is a non-plugin caller of `GetPictureUrlAsync` without an explicit storeLocation, which would require a different in-plugin interception strategy.
