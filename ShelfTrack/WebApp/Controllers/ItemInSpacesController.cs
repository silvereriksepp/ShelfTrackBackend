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
    public class ItemInSpacesController : Controller
    {
        private readonly IAppBLL _bll;

        public ItemInSpacesController(IAppBLL bll)
        {
            _bll = bll;
        }

        // GET: ItemInSpaces
        public async Task<IActionResult> Index()
        {
            var res = await _bll.ItemInSpaceService.AllAsync(User.GetUserId());
            return View(res);
        }

        // GET: ItemInSpaces/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {

            return NotFound();

            }

            var itemInSpace = await _bll.ItemInSpaceService.FindAsync(id.Value, User.GetUserId());
            if (itemInSpace == null)
            {
                return NotFound();
            }

            return View(itemInSpace);
        }

        // GET: ItemInSpaces/Create
        public async Task<IActionResult> Create()
        {
            var vm = new ItemInSpaceCreateEditViewModel
            {
                SpaceSelectList = await GetSpacesSelectListAsync(),
                ItemSelectList = await GetItemsSelectListAsync(),
            };
            return View(vm);
        }

        // POST: ItemInSpaces/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ItemInSpaceCreateEditViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var items = await GetItemsSelectListAsync();
                var matchingItem = items.FirstOrDefault(i => i.Value == vm.ItemInSpace.ItemId.ToString());
                var spaces = await GetSpacesSelectListAsync();
                var matchingSpace = spaces.FirstOrDefault(i => i.Value == vm.ItemInSpace.SpaceId.ToString());

                var itemInSpace = new ItemInSpaceBLL()
                {
                    Id = Guid.NewGuid(),
                    ItemId = vm.ItemInSpace.ItemId,
                    SpaceId = vm.ItemInSpace.SpaceId,
                    Description = (vm.ItemInSpace.Description == null)
                        ? matchingItem!.Text + " -> " + matchingSpace!.Text
                        : vm.ItemInSpace.Description + $" ({matchingItem!.Text + " -> " + matchingSpace!.Text})",
                };
                _bll.ItemInSpaceService.Add(itemInSpace, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            vm.SpaceSelectList = await GetSpacesSelectListAsync();
            vm.ItemSelectList = await GetItemsSelectListAsync();
            return View(vm);
        }

        // GET: ItemInSpaces/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemInSpace = await _bll.ItemInSpaceService.FindAsync(id.Value, User.GetUserId());
            if (itemInSpace == null)
            {
                return NotFound();
            }
            var vm = new ItemInSpaceCreateEditViewModel
            {
                SpaceSelectList = await GetSpacesSelectListAsync(),
                ItemSelectList = await GetItemsSelectListAsync(),
                ItemInSpace = itemInSpace
            };
            vm.ItemInSpace.Id = itemInSpace.Id;

            return View(vm);
        }

        // POST: ItemInSpaces/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ItemInSpaceCreateEditViewModel vm)
        {
            if (id != vm.ItemInSpace.Id)
            {
                Console.WriteLine("siin ei meeldinud");
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _bll.ItemInSpaceService.UpdateAsync(vm.ItemInSpace, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            vm.SpaceSelectList = await GetSpacesSelectListAsync();
            vm.ItemSelectList = await GetItemsSelectListAsync();

            return View(vm);
        }

        // GET: ItemInSpaces/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemInSpace = await _bll.ItemInSpaceService.FindAsync(id.Value, User.GetUserId());
            if (itemInSpace == null)
            {
                return NotFound();
            }

            return View(itemInSpace);
        }

        // POST: ItemInSpaces/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _bll.ItemInSpaceService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<SelectList> GetSpacesSelectListAsync(Guid? selectedValue = null)
        {
            IEnumerable<SpaceBLL> spaces;

            if (selectedValue != null)
            {
                spaces = await _bll.SpaceService.AllAsyncWithout(selectedValue.Value, User.GetUserId());
            }
            else
            {
                spaces = await _bll.SpaceService.AllAsync(User.GetUserId());
            }

            var selectList = spaces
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
