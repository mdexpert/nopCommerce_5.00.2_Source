using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Topics;
using Nop.Plugin.Api.Rest.Infrastructure;
using Nop.Plugin.Api.Rest.Models;
using Nop.Services.Stores;
using Nop.Services.Topics;

namespace Nop.Plugin.Api.Rest.Controllers
{
    [ApiController]
    [Route("api/rest/topics")]
    public class TopicsController : ControllerBase
    {
        private readonly ITopicService _topicService;
        private readonly IStoreContext _storeContext;

        public TopicsController(ITopicService topicService, IStoreContext storeContext)
        {
            _topicService = topicService;
            _storeContext = storeContext;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<TopicDto>>> GetAll()
        {
            var store = await _storeContext.GetCurrentStoreAsync();
            var topics = await _topicService.GetAllTopicsAsync(store.Id, showHidden: false);
            var result = new PagedResult<TopicDto>
            {
                PageIndex = 0,
                PageSize = topics.Count,
                TotalCount = topics.Count,
                Items = topics.Select(t => new TopicDto
                {
                    Id = t.Id,
                    SystemName = t.SystemName,
                    Title = t.Title,
                    Body = t.Body,
                    Published = t.Published
                }).ToList()
            };
            return Ok(result);
        }

        [HttpGet("{systemName}")]
        public async Task<IActionResult> GetBySystemName(string systemName)
        {
            var store = await _storeContext.GetCurrentStoreAsync();
            var topic = await _topicService.GetTopicBySystemNameAsync(systemName, store.Id);
            if (topic == null) return NotFound();
            return Ok(new TopicDto
            {
                Id = topic.Id,
                SystemName = topic.SystemName,
                Title = topic.Title,
                Body = topic.Body,
                Published = topic.Published
            });
        }
    }
}
