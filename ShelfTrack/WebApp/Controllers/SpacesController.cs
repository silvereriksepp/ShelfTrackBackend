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
    public class SpacesController : Controller
    {

        private readonly IAppBLL _bll;

        public SpacesController(IAppBLL bll)
        {
            _bll = bll;
        }

        // GET: Spaces
        public async Task<IActionResult> Index()
        {
            Console.WriteLine(User.GetUserId());
            var res = await _bll.SpaceService.AllAsync(User.GetUserId());
            return View(res);
        }

        // GET: Spaces/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var space = await _bll.SpaceService.FindAsync(id.Value, User.GetUserId());

            if (space == null)
            {
                return NotFound();
            }

            return View(space);
        }

        // GET: Spaces/Create
        public async Task<IActionResult> Create()
        {
            var vm = new SpaceCreateEditViewModel()
            {
                SpaceSelectList = await GetSpaceSelectListAsync(),
            };
        return View(vm);

        }

        // POST: Spaces/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SpaceCreateEditViewModel vm)
        {
            if (ModelState.IsValid)
            {

                _bll.SpaceService.Add(vm.Space, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            vm.SpaceSelectList = await GetSpaceSelectListAsync(vm.Space);


            return View(vm);

        }

        // GET: Spaces/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var space = await _bll.SpaceService.FindAsync(id.Value, User.GetUserId());
            if (space == null)
            {
                return NotFound();
            }

            var vm = new SpaceCreateEditViewModel()
            {
                SpaceSelectList = await GetSpaceSelectListAsync(space),
                Space = space
            };
            return View(vm);

        }

        // POST: Spaces/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, SpaceCreateEditViewModel vm)
        {
            if (id != vm.Space.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _bll.SpaceService.UpdateAsync(vm.Space, User.GetUserId());
                await _bll.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            vm.SpaceSelectList = await GetSpaceSelectListAsync(vm.Space);

            return View(vm);

        }

        // GET: Space/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var space = await _bll.SpaceService.FindAsync(id.Value, User.GetUserId());

            if (space == null)
            {
                return NotFound();
            }

            return View(space);

        }

        // POST: Spaces/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _bll.SpaceService.RemoveAsync(id, User.GetUserId());
            await _bll.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        private async Task<SelectList> GetSpaceSelectListAsync(SpaceBLL? selectedValue = null)
        {
            IEnumerable<SpaceBLL> space;

            if (selectedValue != null)
            {
                space = await _bll.SpaceService.AllAsyncWithout(selectedValue.Id, User.GetUserId());
            }
            else
            {
                space = await _bll.SpaceService.AllAsync(User.GetUserId());
            }

            var selectList = space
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

