using App.BLL.DTO;
using App.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Base.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApp.Models;

namespace WebApp.Controllers
{
    [Authorize]
    public class LentOutsController : Controller
    {
        private readonly IAppBLL _bll;

        public LentOutsController(IAppBLL bll)
        {
            _bll = bll;
        }

        // GET: LentOuts
        public async Task<IActionResult> Index()
        {
            var res = await _bll.LentOutService.AllAsync(User.GetUserId());
            return View(res);
        }

        // GET: LentOuts/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lentOut = await _bll.LentOutService.FindAsync(id.Value, User.GetUserId());
            if (lentOut == null)
            {
                return NotFound();
            }

            return View(lentOut);
        }

        // GET: LentOuts/Create

        public async Task<IActionResult> Create()
        {

            var vm = new LentOutCreateEditViewModel
            {
                ItemSelectList = await GetItemsSelectListAsync()
            };
            return View(vm);
        }

        // POST: LentOuts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LentOutCreateEditViewModel vm)
        {
            var items = await GetItemsSelectListAsync();
            var matchingItem = items.FirstOrDefault(i => i.Value == vm.LentOut.ItemId.ToString());
            if (ModelState.IsValid)
            {
                vm.LentOut.Description += $" ({matchingItem!.Text} lent on: {DateTime.Now.Day}-{DateTime.Now.Month}-{DateTime.Now.Year})";
                _bll.LentOutService.Add(vm.LentOut, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            vm.ItemSelectList = await GetItemsSelectListAsync();

            return View(vm);
        }

        // GET: LentOuts/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lentOut = await _bll.LentOutService.FindAsync(id.Value, User.GetUserId());
            if (lentOut == null)
            {
                return NotFound();
            }

            var vm = new LentOutCreateEditViewModel
            {
                ItemSelectList = await GetItemsSelectListAsync(),
                LentOut = lentOut
            };

            return View(vm);
        }

        // POST: LentOuts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, LentOutCreateEditViewModel vm)
        {
            if (id != vm.LentOut.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _bll.LentOutService.UpdateAsync(vm.LentOut, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            vm.ItemSelectList = await GetItemsSelectListAsync();

            return View(vm);
        }

        // GET: LentOuts/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lentOut = await _bll.LentOutService.FindAsync(id.Value, User.GetUserId());
            if (lentOut == null)
            {
                return NotFound();
            }
            return View(lentOut);
        }

        // POST: LentOuts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _bll.LentOutService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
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
