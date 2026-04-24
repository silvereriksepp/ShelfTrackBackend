using App.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using App.DAL.EF;
using App.Domain;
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
    [Produces("application/json")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class CategoriesController : ControllerBase
    {
        private readonly IAppBLL _bll;
        private readonly App.BLL.Mappers.CategoryMapperBLL _mapper = new();


        public CategoriesController(IAppBLL bll)
        {
            _bll = bll;
        }


        /// <summary>
        /// Get all categories for the current user.
        /// </summary>
        /// <returns>List of categories.</returns>
        /// <response code="200">Returns the list of categories.</response>
        /// <response code="404">No categories found for the user.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<App.BLL.DTO.CategoryBLL>), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<IEnumerable<App.BLL.DTO.CategoryBLL>>> GetCategories()
        {
            var data = await _bll.CategoryService.AllAsync(User.GetUserId());
            return data.ToList();
        }


        /// <summary>
        /// Get all categories filtered for the current user.
        /// </summary>
        /// <param name="filterRequestCategory">Filter request containing categoryID or null.</param>
        /// <returns>List of filtered categories.</returns>
        /// <response code="200">Returns the filtered list of categories.</response>
        /// <response code="404">No categories found for the filter.</response>
        [HttpPost("filter")]
        [ProducesResponseType(typeof(IEnumerable<App.BLL.DTO.CategoryBLL>), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<IEnumerable<App.BLL.DTO.CategoryBLL>>> GetItemsFiltered(
            [FromBody] FilterRequestCategory filterRequestCategory)
        {
            var data = await _bll.GetCategorySelectionAsync(User.GetUserId(), filterRequestCategory.CategoryId);
            return data.ToList();
        }


        /// <summary>
        /// Get category by id owned by the current user.
        /// </summary>
        /// <param name="id">Category ID.</param>
        /// <returns>The category if found.</returns>
        /// <response code="200">Returns the category.</response>
        /// <response code="404">Category not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(App.BLL.DTO.CategoryBLL), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<App.BLL.DTO.CategoryBLL>> GetCategory(Guid id)
        {
            var person = await _bll.CategoryService.FindAsync(id, User.GetUserId());

            if (person == null)
            {
                return NotFound();
            }

            return person;
        }

        /// <summary>
        /// Update a category.
        /// </summary>
        /// <param name="id">Category ID.</param>
        /// <param name="category">Category data.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Category updated successfully.</response>
        /// <response code="400">ID mismatch.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> PutCategory(Guid id, App.BLL.DTO.CategoryBLL category)
        {
            if (id != category.Id)
            {
                return BadRequest();
            }

            await _bll.CategoryService.UpdateAsync(category, User.GetUserId());
            await _bll.SaveChangesAsync();

            return NoContent();
        }


        /// <summary>
        /// Create a new category.
        /// </summary>
        /// <param name="category">Category data.</param>
        /// <returns>The created category.</returns>
        /// <response code="201">Category created successfully.</response>
        [HttpPost]
        [ProducesResponseType(typeof(App.BLL.DTO.CategoryBLL), 201)]
        public async Task<ActionResult<App.BLL.DTO.CategoryBLL>> PostCategory(App.BLL.DTO.CategoryBLL category)
        {
            var bllEntity = category;
            _bll.CategoryService.Add(bllEntity, User.GetUserId());
            await _bll.SaveChangesAsync();

            return CreatedAtAction("GetCategory", new
            {
                id = bllEntity.Id,
                version = HttpContext.GetRequestedApiVersion()!.ToString()
            }, category);
        }

        /// <summary>
        /// Delete category by id owned by the current user.
        /// </summary>
        /// <param name="id">Category ID.</param>
        /// <returns>No content.</returns>
        /// <response code="204">Category deleted successfully.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            await _bll.CategoryService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return NoContent();
        }
    }
}