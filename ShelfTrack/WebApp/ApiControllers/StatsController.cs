using App.BLL.DTO;
using App.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Base.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace WebApp.ApiControllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class StatsController : ControllerBase
    {
        private readonly IAppBLL _bll;
        private readonly App.BLL.Mappers.CategoryMapperBLL _mapper = new();

        public StatsController(IAppBLL bll)
        {
            _bll = bll;
        }

        /// <summary>
        /// Get statistics for the current user
        /// </summary>
        /// <remarks>Returns statistics for the authenticated user.</remarks>
        /// <response code="200">Returns the user's statistics</response>
        /// <response code="401">Unauthorized</response>
        [Authorize]
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(UserStats), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<UserStats>> Stats()
        {
            var stats = await _bll.GetStats(User.GetUserId());
            return Ok(stats);
        }

        /// <summary>
        /// Get global statistics (anonymous access)
        /// </summary>
        /// <remarks>Returns global statistics such as item and user count. Accessible without authentication.</remarks>
        /// <response code="200">Returns global statistics</response>
        [AllowAnonymous]
        [HttpGet("2")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(UserStats2), 200)]
        public async Task<ActionResult<UserStats2>> Stats2()
        {
            var items = await _bll.ItemService.AllAsync();
            var stats = new UserStats2()
            {
                ItemCount = items.Count(),
                UserCount = await _bll.GetUsersCountAsync()
            };
            return Ok(stats);
        }
    }
}
