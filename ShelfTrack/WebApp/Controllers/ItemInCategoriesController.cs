using App.BLL.DTO;
using App.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using App.DAL.EF;
using App.Domain;
using Base.Helpers;
using Microsoft.AspNetCore.Authorization;
using WebApp.Models;

namespace WebApp.Controllers
{
    [Authorize]
    public class ItemInCategoriesController : Controller
    {
        private readonly IAppBLL _bll;

        public ItemInCategoriesController(IAppBLL bll)
        {
            _bll = bll;
        }

        // GET: ItemInCategories
        public async Task<IActionResult> Index()
        {
            var res = await _bll.ItemInCategoryService.AllAsync(User.GetUserId());
            return View(res);
        }

        // GET: ItemInCategories/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemInCategory = await _bll.ItemInCategoryService.FindAsync(id.Value, User.GetUserId());
            if (itemInCategory == null)
            {
                return NotFound();
            }

            return View(itemInCategory);
        }

        // GET: ItemInCategories/Create
        public async Task<IActionResult> Create()
        {
            var vm = new ItemInCategoriesCreateEditViewModel
            {
                CategorySelectList = await GetCategoriesSelectListAsync(),
                ItemSelectList = await GetItemsSelectListAsync(),
            };
            return View(vm);
        }

        // POST: ItemInCategories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ItemInCategoriesCreateEditViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var items = await GetItemsSelectListAsync();
                var matchingItem = items.FirstOrDefault(i => i.Value == vm.ItemInCategory.ItemId.ToString());
                var categories = await GetCategoriesSelectListAsync();
                var matchingCategory = categories.FirstOrDefault(i => i.Value == vm.ItemInCategory.CategoryId.ToString());

                var itemInCategory = new ItemInCategoryBLL()
                {
                    Id = Guid.NewGuid(),
                    ItemId = vm.ItemInCategory.ItemId,
                    CategoryId = vm.ItemInCategory.CategoryId,
                    Description = (vm.ItemInCategory.Description == null)
                        ? matchingItem!.Text + " -> " + matchingCategory!.Text
                            : vm.ItemInCategory.Description + $" ({matchingItem!.Text + " -> " + matchingCategory!.Text})",
                };
                _bll.ItemInCategoryService.Add(itemInCategory, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            vm.CategorySelectList = await GetCategoriesSelectListAsync();
            vm.ItemSelectList = await GetItemsSelectListAsync();
            return View(vm);
        }

        // GET: ItemInCategories/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemInCategory = await _bll.ItemInCategoryService.FindAsync(id.Value, User.GetUserId());
            if (itemInCategory == null)
            {
                return NotFound();
            }
            var vm = new ItemInCategoriesCreateEditViewModel
            {
                CategorySelectList = await GetCategoriesSelectListAsync(),
                ItemSelectList = await GetItemsSelectListAsync(),
                ItemInCategory = itemInCategory
            };
            vm.ItemInCategory.Id = itemInCategory.Id;

            return View(vm);
        }

        // POST: ItemInCategories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ItemInCategoriesCreateEditViewModel vm)
        {
            if (id != vm.ItemInCategory.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _bll.ItemInCategoryService.UpdateAsync(vm.ItemInCategory, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            vm.CategorySelectList = await GetCategoriesSelectListAsync();
            vm.ItemSelectList = await GetItemsSelectListAsync();

            return View(vm);
        }

        // GET: ItemInCategories/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemInCategory = await _bll.ItemInCategoryService.FindAsync(id.Value, User.GetUserId());
            if (itemInCategory == null)
            {
                return NotFound();
            }

            return View(itemInCategory);
        }

        // POST: ItemInCategories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _bll.ItemInCategoryService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<SelectList> GetCategoriesSelectListAsync(Guid? selectedValue = null)
        {
            IEnumerable<CategoryBLL> categories;

            if (selectedValue != null)
            {
                categories = await _bll.CategoryService.AllAsyncWithout(selectedValue.Value, User.GetUserId());
            }
            else
            {
                categories = await _bll.CategoryService.AllAsync(User.GetUserId());
            }

            var selectList = categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .Prepend(new SelectListItem
                {
                    Value = string.Empty,
                    Text = Base.Resources.Common.Commons.None
                });

            return new SelectList(selectList, "Value", "Text", selectedValue?.ToString());
        }

        private async Task<SelectList> GetItemsSelectListAsync(Guid? selectedValue = null)
        {
            IEnumerable<ItemBLL> items;

            if (selectedValue != null)
            {
                items = await _bll.ItemService.AllAsyncWithout(selectedValue.Value, User.GetUserId());
            }
            else
            {
                items = await _bll.ItemService.AllAsync(User.GetUserId());
            }

            var selectList = items
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .Prepend(new SelectListItem
                {
                    Value = string.Empty,
                    Text = Base.Resources.Common.Commons.None
                });

            return new SelectList(selectList, "Value", "Text", selectedValue?.ToString());
        }
    }
}
