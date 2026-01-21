using System.Threading.Tasks;
using LastSimulation.Context;
using LastSimulation.Models;
using LastSimulation.ViewModels.CategoryViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LastSimulation.Areas.Admin.Controllers;
[Area("Admin")]
    public class CategoryController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories.Select(x => new CategoryGetVM()
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Category category = new()
            {
                Name = vm.Name
            };

            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {

            var existCategory = await _context.Categories.FindAsync(id);
            if (existCategory == null)
            {
                return NotFound();
            }

            CategoryUpdateVM category = new()
            {
                Name=existCategory.Name
            };

            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Update(CategoryUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var category = await _context.Categories.FirstOrDefaultAsync(x=>x.Id==vm.Id);
            if (category == null)
            {
                return NotFound(); 
            }

            category.Name = vm.Name;

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        }

