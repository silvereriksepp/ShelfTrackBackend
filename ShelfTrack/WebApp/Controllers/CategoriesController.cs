using App.BLL.DTO;
using App.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Base.Helpers;
using Microsoft.AspNetCore.Authorization;
using WebApp.Models;

namespace WebApp.Controllers
{
    [Authorize]
    public class CategoriesController : Controller
    {

        private readonly IAppBLL _bll;

        public CategoriesController(IAppBLL bll)
        {
            _bll = bll;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            Console.WriteLine(User.GetUserId());
            var res = await _bll.CategoryService.AllAsync(User.GetUserId());
            return View(res);
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _bll.CategoryService.FindAsync(id.Value, User.GetUserId());

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Categories/Create
        public async Task<IActionResult> Create()
        {
            var vm = new CategoryCreateEditViewModel()
            {
                CategorySelectList = await GetCategoriesSelectListAsync(),
            };
        return View(vm);

        }

        // POST: Categories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateEditViewModel vm)
        {
            if (ModelState.IsValid)
            {

                _bll.CategoryService.Add(vm.Category, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            vm.CategorySelectList = await GetCategoriesSelectListAsync(vm.Category);


            return View(vm);

        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _bll.CategoryService.FindAsync(id.Value, User.GetUserId());
            if (category == null)
            {
                return NotFound();
            }

            var vm = new CategoryCreateEditViewModel()
            {
                CategorySelectList = await GetCategoriesSelectListAsync(category),
                Category = category
            };
            return View(vm);

        }

        // POST: Categories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CategoryCreateEditViewModel vm)
        {
            if (id != vm.Category.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _bll.CategoryService.UpdateAsync(vm.Category, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            vm.CategorySelectList = await GetCategoriesSelectListAsync(vm.Category);

            return View(vm);

        }

        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _bll.CategoryService.FindAsync(id.Value, User.GetUserId());

            if (category == null)
            {
                return NotFound();
            }

            return View(category);

        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _bll.CategoryService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        private async Task<SelectList> GetCategoriesSelectListAsync(CategoryBLL? selectedValue = null)
        {
            IEnumerable<CategoryBLL> categories;

            if (selectedValue != null)
            {
                categories = await _bll.CategoryService.AllAsyncWithout(selectedValue.Id, User.GetUserId());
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


    }
}

