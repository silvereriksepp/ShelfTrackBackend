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
    public class LentOutsController : ControllerBase
    {
        private readonly IAppBLL _bll;
        private readonly App.BLL.Mappers.LentOutMapperBLL _mapper = new();

        public LentOutsController(IAppBLL bll)
        {
            _bll = bll;
        }

        /// <summary>
        /// Get all LentOuts for current user
        /// </summary>
        /// <remarks>Returns a list of LentOut objects owned by the current user.</remarks>
        /// <response code="200">Returns the list of LentOuts</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<App.BLL.DTO.LentOutBLL>), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IEnumerable<App.BLL.DTO.LentOutBLL>>> GetLentOuts()
        {
            var data = await _bll.LentOutService.AllAsync(User.GetUserId());
            return data.ToList();
        }

        /// <summary>
        /// Get LentOut by id - owned by current user
        /// </summary>
        /// <param name="id">LentOut ID</param>
        /// <remarks>Returns a single LentOut object if found and owned by the current user.</remarks>
        /// <response code="200">Returns the requested LentOut</response>
        /// <response code="404">If the LentOut is not found</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(App.BLL.DTO.LentOutBLL), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<App.BLL.DTO.LentOutBLL>> GetLentOut([FromRoute] Guid id)
        {
            var entity = await _bll.LentOutService.FindAsync(id, User.GetUserId());

            if (entity == null)
            {
                return NotFound();
            }

            return entity;
        }

        /// <summary>
        /// Update LentOut
        /// </summary>
        /// <param name="id">LentOut ID</param>
        /// <param name="lentOut">Updated LentOut object</param>
        /// <remarks>Updates an existing LentOut owned by the current user.</remarks>
        /// <response code="204">LentOut updated successfully</response>
        /// <response code="400">If the ID does not match</response>
        /// <response code="401">Unauthorized</response>
        [HttpPut("{id}")]
        [Consumes("application/json")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> PutLentOut([FromRoute] Guid id, [FromBody] App.BLL.DTO.LentOutBLL lentOut)
        {
            if (id != lentOut.Id)
            {
                return BadRequest();
            }

            await _bll.LentOutService.UpdateAsync(lentOut, User.GetUserId());
            await _bll.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Create new LentOut
        /// </summary>
        /// <param name="lentOut">LentOut object to create</param>
        /// <remarks>Creates a new LentOut for the current user.</remarks>
        /// <response code="201">LentOut created successfully</response>
        /// <response code="400">If the request body is invalid</response>
        /// <response code="401">Unauthorized</response>
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(App.BLL.DTO.LentOutBLL), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<App.BLL.DTO.LentOutBLL>> PostLentOut([FromBody] App.BLL.DTO.LentOutBLL lentOut)
        {
            var bllEntity = lentOut;
            _bll.LentOutService.Add(bllEntity, User.GetUserId());
            await _bll.SaveChangesAsync();

            return CreatedAtAction("GetLentOut", new
            {
                id = bllEntity.Id,
                version = HttpContext.GetRequestedApiVersion()!.ToString()
            }, lentOut);
        }

        /// <summary>
        /// Delete LentOut by id - owned by current user
        /// </summary>
        /// <param name="id">LentOut ID</param>
        /// <remarks>Deletes a LentOut owned by the current user.</remarks>
        /// <response code="204">LentOut deleted successfully</response>
        /// <response code="401">Unauthorized</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> DeleteLentOut([FromRoute] Guid id)
        {
            await _bll.LentOutService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return NoContent();
        }
    }
}
