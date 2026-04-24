using App.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Asp.Versioning;
using Base.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using WebApp.Models;

namespace WebApp.ApiControllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class SpacesController : ControllerBase
    {
        private readonly IAppBLL _bll;
        private readonly App.BLL.Mappers.SpaceMapperBLL _mapper = new();

        public SpacesController(IAppBLL bll)
        {
            _bll = bll;
        }

        /// <summary>
        /// Get all spaces for current user
        /// </summary>
        /// <returns>List of spaces</returns>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<App.BLL.DTO.SpaceBLL>), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IEnumerable<App.BLL.DTO.SpaceBLL>>> GetSpaces()
        {
            var data = await _bll.SpaceService.AllAsync(User.GetUserId());
            return data.ToList();
        }

        /// <summary>
        /// Get space by id - owned by current user
        /// </summary>
        /// <param name="id">Space ID</param>
        /// <returns>The requested space</returns>
        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(App.BLL.DTO.SpaceBLL), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<App.BLL.DTO.SpaceBLL>> GetSpace([FromRoute] Guid id)
        {
            var space = await _bll.SpaceService.FindAsync(id, User.GetUserId());

            if (space == null)
            {
                return NotFound();
            }

            return space;
        }

        /// <summary>
        /// Get all spaces filtered for current user
        /// </summary>
        /// <param name="filterRequestSpace">Filter request containing spaceID or null</param>
        /// <returns>List of filtered spaces</returns>
        [HttpPost("filter")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<App.BLL.DTO.SpaceBLL>), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IEnumerable<App.BLL.DTO.SpaceBLL>>> GetItemsFiltered([FromBody] FilterRequestSpace filterRequestSpace)
        {
            var data = await _bll.GetSpaceSelectionAsync(User.GetUserId(), filterRequestSpace.SpaceId);
            return data.ToList();
        }

        /// <summary>
        /// Update space
        /// </summary>
        /// <param name="id">Space ID</param>
        /// <param name="space">Updated space object</param>
        /// <returns>No content</returns>
        [HttpPut("{id}")]
        [Consumes("application/json")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> PutSpace([FromRoute] Guid id, [FromBody] App.BLL.DTO.SpaceBLL space)
        {
            if (id != space.Id)
            {
                return BadRequest();
            }

            await _bll.SpaceService.UpdateAsync(space, User.GetUserId());
            await _bll.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Create new space
        /// </summary>
        /// <param name="space">Space object to create</param>
        /// <returns>The created space</returns>
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(App.BLL.DTO.SpaceBLL), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<App.BLL.DTO.SpaceBLL>> PostSpace([FromBody] App.BLL.DTO.SpaceBLL space)
        {
            var bllEntity = space;
            _bll.SpaceService.Add(bllEntity, User.GetUserId());
            await _bll.SaveChangesAsync();

            return CreatedAtAction("GetSpace", new
            {
                id = bllEntity.Id,
                version = HttpContext.GetRequestedApiVersion()!.ToString()
            }, space);
        }

        /// <summary>
        /// Delete space by id - owned by current user
        /// </summary>
        /// <param name="id">Space ID</param>
        /// <returns>No content</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> DeleteSpace([FromRoute] Guid id)
        {
            await _bll.SpaceService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return NoContent();
        }
    }
}
