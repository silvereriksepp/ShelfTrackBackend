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
    public class ItemInSpaceController : ControllerBase
    {
        private readonly IAppBLL _bll;
        private readonly App.BLL.Mappers.ItemInSpaceMapperBLL _mapper = new();

        public ItemInSpaceController(IAppBLL bll)
        {
            _bll = bll;
        }

        /// <summary>
        /// Get all ItemInSpaces for current user
        /// </summary>
        /// <remarks>Returns a list of ItemInSpace objects owned by the current user.</remarks>
        /// <response code="200">Returns the list of ItemInSpaces</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<App.BLL.DTO.ItemInSpaceBLL>), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IEnumerable<App.BLL.DTO.ItemInSpaceBLL>>> GetItemInSpaces()
        {
            var data = await _bll.ItemInSpaceService.AllAsync(User.GetUserId());
            return data.ToList();
        }

        /// <summary>
        /// Get ItemInSpace by id - owned by current user
        /// </summary>
        /// <param name="id">ItemInSpace ID</param>
        /// <remarks>Returns a single ItemInSpace object if found and owned by the current user.</remarks>
        /// <response code="200">Returns the requested ItemInSpace</response>
        /// <response code="404">If the ItemInSpace is not found</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(App.BLL.DTO.ItemInSpaceBLL), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<App.BLL.DTO.ItemInSpaceBLL>> GetItemInSpace([FromRoute] Guid id)
        {
            var entity = await _bll.ItemInSpaceService.FindAsync(id, User.GetUserId());

            if (entity == null)
            {
                return NotFound();
            }

            return entity;
        }

        /// <summary>
        /// Update ItemInSpace
        /// </summary>
        /// <param name="id">ItemInSpace ID</param>
        /// <param name="itemInSpace">Updated ItemInSpace object</param>
        /// <remarks>Updates an existing ItemInSpace owned by the current user.</remarks>
        /// <response code="204">ItemInSpace updated successfully</response>
        /// <response code="400">If the ID does not match</response>
        /// <response code="401">Unauthorized</response>
        [HttpPut("{id}")]
        [Consumes("application/json")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> PutItemInSpace([FromRoute] Guid id, [FromBody] App.BLL.DTO.ItemInSpaceBLL itemInSpace)
        {
            if (id != itemInSpace.Id)
            {
                return BadRequest();
            }

            await _bll.ItemInSpaceService.UpdateAsync(itemInSpace, User.GetUserId());
            await _bll.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Create new ItemInSpace
        /// </summary>
        /// <param name="itemInSpace">ItemInSpace object to create</param>
        /// <remarks>Creates a new ItemInSpace for the current user.</remarks>
        /// <response code="201">ItemInSpace created successfully</response>
        /// <response code="400">If the request body is invalid</response>
        /// <response code="401">Unauthorized</response>
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(App.BLL.DTO.ItemInSpaceBLL), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<App.BLL.DTO.ItemInSpaceBLL>> PostItemInSpace([FromBody] App.BLL.DTO.ItemInSpaceBLL itemInSpace)
        {
            var bllEntity = itemInSpace;
            _bll.ItemInSpaceService.Add(bllEntity, User.GetUserId());
            await _bll.SaveChangesAsync();

            return CreatedAtAction("GetItemInSpace", new
            {
                id = bllEntity.Id,
                version = HttpContext.GetRequestedApiVersion()!.ToString()
            }, itemInSpace);
        }

        /// <summary>
        /// Delete ItemInSpace by id - owned by current user
        /// </summary>
        /// <param name="id">ItemInSpace ID</param>
        /// <remarks>Deletes an ItemInSpace owned by the current user.</remarks>
        /// <response code="204">ItemInSpace deleted successfully</response>
        /// <response code="401">Unauthorized</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> DeleteItemInSpace([FromRoute] Guid id)
        {
            await _bll.ItemInSpaceService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return NoContent();
        }
    }
}
