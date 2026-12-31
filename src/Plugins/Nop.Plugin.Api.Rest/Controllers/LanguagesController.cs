using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Localization;
using Nop.Plugin.Api.Rest.Infrastructure;
using Nop.Plugin.Api.Rest.Models;
using Nop.Services.Localization;

namespace Nop.Plugin.Api.Rest.Controllers
{
    [ApiController]
    [Route("api/rest/languages")]
    public class LanguagesController : ControllerBase
    {
        private readonly ILanguageService _languageService;

        public LanguagesController(ILanguageService languageService)
        {
            _languageService = languageService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<LanguageDto>>> GetAll()
        {
            var languages = await _languageService.GetAllLanguagesAsync();
            var result = new PagedResult<LanguageDto>
            {
                PageIndex = 0,
                PageSize = languages.Count,
                TotalCount = languages.Count,
                Items = languages.Select(l => new LanguageDto
                {
                    Id = l.Id,
                    Name = l.Name,
                    LanguageCulture = l.LanguageCulture,
                    UniqueSeoCode = l.UniqueSeoCode,
                    FlagImageFileName = l.FlagImageFileName,
                    Rtl = l.Rtl,
                    LimitedToStores = l.LimitedToStores,
                    DefaultCurrencyId = l.DefaultCurrencyId,
                    Published = l.Published,
                    DisplayOrder = l.DisplayOrder
                }).ToList()
            };
            return Ok(result);
        }
    }
}
