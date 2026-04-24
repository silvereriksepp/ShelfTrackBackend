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
    [Produces("application/json")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class ItemInCategoriesController : ControllerBase
    {
        private readonly IAppBLL _bll;
        private readonly App.BLL.Mappers.ItemInCategoryMapperBLL _mapper = new();

        public ItemInCategoriesController(IAppBLL bll)
        {
            _bll = bll;
        }

        /// <summary>
        /// Get all ItemInCategories for the current user.
        /// </summary>
        /// <returns>List of ItemInCategories.</returns>
        /// <response code="200">Returns the list of ItemInCategories.</response>
        /// <response code="404">No ItemInCategories found for the user.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<App.BLL.DTO.ItemInCategoryBLL>), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<IEnumerable<App.BLL.DTO.ItemInCategoryBLL>>> GetItemInCategories()
        {
            var data = await _bll.ItemInCategoryService.AllAsync(User.GetUserId());
            return data.ToList();
        }

        /// <summary>
        /// Get ItemInCategory by id owned by the current user.
        /// </summary>
        /// <param name="id">ItemInCategory ID.</param>
        /// <returns>The ItemInCategory if found.</returns>
        /// <response code="200">Returns the ItemInCategory.</response>
        /// <response code="404">ItemInCategory not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(App.BLL.DTO.ItemInCategoryBLL), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<App.BLL.DTO.ItemInCategoryBLL>> GetItemInCategory(Guid id)
        {
            var entity = await _bll.ItemInCategoryService.FindAsync(id, User.GetUserId());

            if (entity == null)
            {
                return NotFound();
            }

            return entity;
        }

        /// <summary>
        /// Update an ItemInCategory.
        /// </summary>
        /// <param name="id">ItemInCategory ID.</param>
        /// <param name="itemInCategory">ItemInCategory data.</param>
        /// <returns>No content.</returns>
        /// <response code="204">ItemInCategory updated successfully.</response>
        /// <response code="400">ID mismatch.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> PutItemInCategory(Guid id, App.BLL.DTO.ItemInCategoryBLL itemInCategory)
        {
            if (id != itemInCategory.Id)
            {
                return BadRequest();
            }

            await _bll.ItemInCategoryService.UpdateAsync(itemInCategory, User.GetUserId());
            await _bll.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Create a new ItemInCategory.
        /// </summary>
        /// <param name="itemInCategory">ItemInCategory data.</param>
        /// <returns>The created ItemInCategory.</returns>
        /// <response code="201">ItemInCategory created successfully.</response>
        [HttpPost]
        [ProducesResponseType(typeof(App.BLL.DTO.ItemInCategoryBLL), 201)]
        public async Task<ActionResult<App.BLL.DTO.ItemInCategoryBLL>> PostItemInCategory(App.BLL.DTO.ItemInCategoryBLL itemInCategory)
        {
            var bllEntity = itemInCategory;
            _bll.ItemInCategoryService.Add(bllEntity, User.GetUserId());
            await _bll.SaveChangesAsync();

            return CreatedAtAction("GetItemInCategory", new
            {
                id = bllEntity.Id,
                version = HttpContext.GetRequestedApiVersion()!.ToString()
            }, itemInCategory);
        }

        /// <summary>
        /// Delete ItemInCategory by id owned by the current user.
        /// </summary>
        /// <param name="id">ItemInCategory ID.</param>
        /// <returns>No content.</returns>
        /// <response code="204">ItemInCategory deleted successfully.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> DeleteItemInCategory(Guid id)
        {
            await _bll.ItemInCategoryService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return NoContent();
        }
    }
}
