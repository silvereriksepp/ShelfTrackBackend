using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.BLL.DTO;
using App.BLL.Interfaces;
using Microsoft.AspNetCore.Http;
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
    public class ItemsController : ControllerBase
    {
        private readonly IAppBLL _bll;
        private readonly App.BLL.Mappers.ItemMapperBLL _mapper = new();


        public ItemsController(IAppBLL bll)
        {
            _bll = bll;
        }


        /// <summary>
        /// Get all items for current user
        /// </summary>
        /// <returns>List of items</returns>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<App.BLL.DTO.ItemBLL>), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IEnumerable<App.BLL.DTO.ItemBLL>>> GetItems()
        {
            var data = await _bll.ItemService.AllAsync(User.GetUserId());
            return data.ToList();
        }


        /// <summary>
        /// Get items based on filters string, categories and/or spaces
        /// </summary>
        /// <param name="filterRequestItem">Filter request containing search filter, category IDs, and space IDs</param>
        /// <returns>List of filtered items</returns>
        [HttpPost("filter")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(IEnumerable<App.BLL.DTO.ItemBLL>), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IEnumerable<App.BLL.DTO.ItemBLL>>> GetItemsFiltered([FromBody] FilterRequestItem filterRequestItem)
        {
            var data = await _bll.GetFilteredItems(
                filterRequestItem.Filter,
                User.GetUserId(),
                filterRequestItem.CategoryIds,
                filterRequestItem.SpaceIds
            );
            return data.ToList();
        }

        /// <summary>
        /// Get item by id - owned by current user
        /// </summary>
        /// <param name="id">Item ID</param>
        /// <returns>The requested item</returns>
        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(App.BLL.DTO.ItemBLL), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<App.BLL.DTO.ItemBLL>> GetItem([FromRoute] Guid id)
        {
            var item = await _bll.ItemService.FindAsync(id, User.GetUserId());

            if (item == null)
            {
                return NotFound();
            }

            return item;
        }

        /// <summary>
        /// Update item
        /// </summary>
        /// <param name="id">Item ID</param>
        /// <param name="entity">Updated item entity</param>
        /// <returns>No content</returns>
        [HttpPut("{id}")]
        [Consumes("application/json")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> PutItem([FromRoute] Guid id, [FromBody] ItemAddEntity entity)
        {
            if (id != entity.Item.Id)
            {
                return BadRequest();
            }
            var itemInCategories = await _bll.ItemInCategoryService.AllAsync(User.GetUserId());
            var oldItemInCategoryId = itemInCategories.FirstOrDefault(iic => iic.ItemId == entity.Item.Id)?.Id;
            Console.WriteLine(oldItemInCategoryId ?? null);
            if (oldItemInCategoryId != default)
            {
                await _bll.ItemInCategoryService.RemoveAsync(oldItemInCategoryId.Value, User.GetUserId());
            }

            var itemInSpaces = await _bll.ItemInSpaceService.AllAsync(User.GetUserId());
            var oldItemInSpaceId = itemInSpaces.FirstOrDefault(iic => iic.ItemId == entity.Item.Id)?.Id;
            if (oldItemInSpaceId != default)
            {
                await _bll.ItemInSpaceService.RemoveAsync(oldItemInSpaceId.Value, User.GetUserId());
            }

            await _bll.ItemService.UpdateAsync(entity.Item, User.GetUserId());
            _bll.AddSpaceAndCatToItem(User.GetUserId(), entity);
            await _bll.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Create new item, can include category and space, where item is located.
        /// </summary>
        /// <param name="entity">Item entity to create</param>
        /// <returns>The created item</returns>
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ItemBLL), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<ItemBLL>> PostItem([FromBody] ItemAddEntity entity)
        {
            if (entity.Item.Id == default || entity.Item.Id == null )
            {
                entity.Item.Id = Guid.NewGuid();   
            }
            _bll.ItemService.Add(entity.Item, User.GetUserId());
            _bll.AddSpaceAndCatToItem(User.GetUserId(), entity);
            await _bll.SaveChangesAsync();

            return CreatedAtAction("GetItem", new
            {
                id = entity.Item.Id,
                version = HttpContext.GetRequestedApiVersion()!.ToString()
            }, entity.Item);
        }

        /// <summary>
        /// Delete item by id - owned by current user
        /// </summary>
        /// <param name="id">Item ID</param>
        /// <returns>No content</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> DeleteItem([FromRoute] Guid id)
        {
            await _bll.ItemService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return NoContent();
        }
    }


}

