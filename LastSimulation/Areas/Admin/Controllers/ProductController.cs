using System.Threading.Tasks;
using LastSimulation.Context;
using LastSimulation.Helpers;
using LastSimulation.Models;
using LastSimulation.ViewModels.CategoryViewModels;
using LastSimulation.ViewModels.ProductViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LastSimulation.Areas.Admin.Controllers;
[Area("Admin")]


public class ProductController(AppDbContext _context, IWebHostEnvironment _env) : Controller
{

    private readonly string folderPath = Path.Combine(_env.WebRootPath, "assets", "img");

    public async Task SendCategoriesWithViewBag()
    {
        var categories = await _context.Categories.ToListAsync();
        ViewBag.Categories=categories;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _context.Products.Select(x => new ProductGetVM()
        {
            Id = x.Id,
            Name = x.Name,
            Description=x.Description,
            Image =x.Image,
            Price = x.Price,
            Category = x.Category.Name
        }).ToListAsync();
        return View(products);
    }

    public async Task<IActionResult> Create()
    {
        await SendCategoriesWithViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateVM vm)
    {
        await SendCategoriesWithViewBag();
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var existCategory = await _context.Categories.AnyAsync(x=>x.Id==vm.CategoryId);
        if (!existCategory)
        {
            ModelState.AddModelError("", "category not foun");
            return View(vm);
        }

        if (!vm.Image.CheckSize(10))
        {
            ModelState.AddModelError("", "image too large");
            return View(vm);
        }
        if (!vm.Image.CheckType("image"))
        {
            ModelState.AddModelError("", "file is not an image type");
            return View(vm);
        }

        string uniqueImageName = await vm.Image.FileUploadAsync(folderPath);

        Product product = new()
        {
            Name=vm.Name,
            Description=vm.Description,
            Image = uniqueImageName,
            Price=vm.Price,
            CategoryId = vm.CategoryId
        };

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {

        var existProduct = await _context.Products.FindAsync(id);
        if (existProduct == null)
        {
            return NotFound();
        }
        ProductUpdateVM product = new()
        {
            Name = existProduct.Name,
            Description = existProduct.Description,
            Price = existProduct.Price,
            CategoryId = existProduct.CategoryId
        };
        await SendCategoriesWithViewBag();

        return View(product);
    }

    [HttpPost]
    public async Task<IActionResult> Update(ProductUpdateVM vm)
    {
        await SendCategoriesWithViewBag();
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var existCategory = await _context.Products.AnyAsync();
        if (!existCategory)
        {
            ModelState.AddModelError("", "category not foun");
            return View(vm);
        }

        var existProduct = await _context.Products.FirstOrDefaultAsync(x => x.Id == vm.Id);
        if (existProduct==null)
        {
            return NotFound();
        }

        if (!vm.Image?.CheckSize(2)?? false)
        {
            ModelState.AddModelError("", "image too large");
            return View(vm);
        }
        if (!vm.Image?.CheckType("image") ?? false)
        {
            ModelState.AddModelError("", "file is not an image type");
            return View(vm);
        }

        existProduct.Name = vm.Name;
        existProduct.Price = vm.Price;
        existProduct.CategoryId = vm.CategoryId;

        if (vm.Image is { })
        {
            var  uniqueName = await vm.Image.FileUploadAsync(folderPath);
            var deletedPath = Path.Combine(folderPath, existProduct.Image);
            FileHelper.DeleteFile(deletedPath);
            existProduct.Image = uniqueName;
        }


         _context.Products.Update(existProduct);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {

        var existProduct = await _context.Products.FindAsync(id);
        if (existProduct == null)
        {
            return NotFound();
        }

        _context.Products.Remove(existProduct);
        await _context.SaveChangesAsync();

        var deletedPath = Path.Combine(folderPath, existProduct.Image);
        FileHelper.DeleteFile(deletedPath);

        return RedirectToAction(nameof(Index));

    }
}
