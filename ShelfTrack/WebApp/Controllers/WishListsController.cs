using App.BLL.DTO;
using App.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Base.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace WebApp.Controllers
{
    [Authorize]
    public class WishListsController : Controller
    {
        private readonly IAppBLL _bll;

        public WishListsController(IAppBLL bll)
        {
            _bll = bll;
        }

        // GET: WishLists
        public async Task<IActionResult> Index()
        {
            var res = await _bll.WishListService.AllAsync(User.GetUserId());
            return View(res);
        }

        // GET: WishLists/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wishList = await _bll.WishListService.FindAsync(id.Value, User.GetUserId());
            if (wishList == null)
            {
                return NotFound();
            }

            return View(wishList);
        }

        // GET: WishLists/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: WishLists/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WishListBLL wishList)
        {
            if (ModelState.IsValid)
            {
                _bll.WishListService.Add(wishList, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(wishList);
        }

        // GET: WishLists/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wishList = await _bll.WishListService.FindAsync(id.Value, User.GetUserId());
            if (wishList == null)
            {
                return NotFound();
            }
            return View(wishList);
        }

        // POST: WishLists/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, WishListBLL wishList)
        {
            if (id != wishList.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _bll.WishListService.UpdateAsync(wishList, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(wishList);
        }

        // GET: WishLists/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wishList = await _bll.WishListService.FindAsync(id.Value, User.GetUserId());
            if (wishList == null)
            {
                return NotFound();
            }
            return View(wishList);
        }

        // POST: WishLists/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _bll.WishListService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
