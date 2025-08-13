using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PodcastSaaS.Api.Modules.Users.Dtos;
using PodcastSaaS.Api.Modules.Users.Services;
using PodcastSaaS.Api.Shared.Infra.Filters;

namespace PodcastSaaS.Api.Modules.Users.Controllers
{
    [ApiController]
    [Route("users")]
    [Authorize] // exige Bearer, como no seu Nest @ApiBearerAuth
    public class UsersController : ControllerBase
    {
        private readonly ListUserService _listService;
        private readonly UpdateUserService _updateService;

        public UsersController(ListUserService listService, UpdateUserService updateService)
        {
            _listService = listService;
            _updateService = updateService;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] int? page, [FromQuery] int? per_page,
                                              [FromQuery] string? orderBy, [FromQuery] string? orderType)
        {
            var query = new FilterQuery {
                Page = page, PerPage = per_page, OrderBy = orderBy, OrderType = orderType
            };
            var resp = await _listService.Execute(query, HttpContext.RequestAborted);
            return Ok(resp);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateUserRequest body)
        {
            var r = await _updateService.Execute(id, body, HttpContext.RequestAborted);
            return Ok(r);
        }
    }
}
