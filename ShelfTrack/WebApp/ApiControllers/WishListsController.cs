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
    public class WishListsController : ControllerBase
    {
        private readonly IAppBLL _bll;
        private readonly App.BLL.Mappers.WishListMapperBLL _mapper = new();

        public WishListsController(IAppBLL bll)
        {
            _bll = bll;
        }

        /// <summary>
        /// Get all WishLists for current user
        /// </summary>
        /// <remarks>Returns a list of WishList objects owned by the current user.</remarks>
        /// <response code="200">Returns the list of WishLists</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<App.BLL.DTO.WishListBLL>), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IEnumerable<App.BLL.DTO.WishListBLL>>> GetWishLists()
        {
            var data = await _bll.WishListService.AllAsync(User.GetUserId());
            return data.ToList();
        }

        /// <summary>
        /// Get WishList by id - owned by current user
        /// </summary>
        /// <param name="id">WishList ID</param>
        /// <remarks>Returns a single WishList object if found and owned by the current user.</remarks>
        /// <response code="200">Returns the requested WishList</response>
        /// <response code="404">If the WishList is not found</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(App.BLL.DTO.WishListBLL), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<App.BLL.DTO.WishListBLL>> GetWishList([FromRoute] Guid id)
        {
            var entity = await _bll.WishListService.FindAsync(id, User.GetUserId());

            if (entity == null)
            {
                return NotFound();
            }

            return entity;
        }

        /// <summary>
        /// Update WishList
        /// </summary>
        /// <param name="id">WishList ID</param>
        /// <param name="wishList">Updated WishList object</param>
        /// <remarks>Updates an existing WishList owned by the current user.</remarks>
        /// <response code="204">WishList updated successfully</response>
        /// <response code="400">If the ID does not match</response>
        /// <response code="401">Unauthorized</response>
        [HttpPut("{id}")]
        [Consumes("application/json")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> PutWishList([FromRoute] Guid id, [FromBody] App.BLL.DTO.WishListBLL wishList)
        {
            if (id != wishList.Id)
            {
                return BadRequest();
            }

            await _bll.WishListService.UpdateAsync(wishList, User.GetUserId());
            await _bll.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Create new WishList
        /// </summary>
        /// <param name="wishList">WishList object to create</param>
        /// <remarks>Creates a new WishList for the current user.</remarks>
        /// <response code="201">WishList created successfully</response>
        /// <response code="400">If the request body is invalid</response>
        /// <response code="401">Unauthorized</response>
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(App.BLL.DTO.WishListBLL), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<App.BLL.DTO.WishListBLL>> PostWishList([FromBody] App.BLL.DTO.WishListBLL wishList)
        {
            var bllEntity = wishList;
            _bll.WishListService.Add(bllEntity, User.GetUserId());
            await _bll.SaveChangesAsync();

            return CreatedAtAction("GetWishList", new
            {
                id = bllEntity.Id,
                version = HttpContext.GetRequestedApiVersion()!.ToString()
            }, wishList);
        }

        /// <summary>
        /// Delete WishList by id - owned by current user
        /// </summary>
        /// <param name="id">WishList ID</param>
        /// <remarks>Deletes a WishList owned by the current user.</remarks>
        /// <response code="204">WishList deleted successfully</response>
        /// <response code="401">Unauthorized</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> DeleteWishList([FromRoute] Guid id)
        {
            await _bll.WishListService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return NoContent();
        }
    }
}
