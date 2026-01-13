using System.Threading.Tasks;
using Bilet16.Contexts;
using Bilet16.Helpers;
using Bilet16.Models;
using Bilet16.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.EntityFrameworkCore;

namespace Bilet16.Areas.Admin.Controllers;
[Area("Admin")]
public class TrainerController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly string _folderPath;


    public TrainerController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
        _folderPath = Path.Combine(_environment.WebRootPath, "assets", "images");
    }




    public async Task<IActionResult> Index()
    {
        var trainer = await _context.Trainers.Select(x => new TrainerGetVM()
        {
            Id = x.Id,
            Name = x.Name,
            PositionId = x.PositionId,
            ImagePath = x.ImagePath,
            Description= x.Description,

        }).ToListAsync();

        return View(trainer);
    }


    public async Task<IActionResult> Create()
    {
        await _sendPositionsViewBag();
        return View();
    }


    [HttpPost]
    public async Task<IActionResult> Create(TrainerCreateVM vm)
    {
        await _sendPositionsViewBag();

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var existTrainer = await _context.Positions.AnyAsync(x => x.Id == vm.Id);

        if (!existTrainer)
        {
            ModelState.AddModelError("PositionId", "Bu id-e uygun position yoxdur");
        }

        if (!vm.ImagePath?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("ImagePath", "Sekliniz 2-mb dan artiq ola bilmez ala!");
            return View(vm);
        }

        if (!vm.ImagePath?.CheckType() ?? false)
        {
            ModelState.AddModelError("ImagePath", "Yalniz sekil formatinda data daxil ede bilersiniz!");
            return View(vm);
        }

        string uniqueFolderPath = await vm.ImagePath.FileUploadAsync(_folderPath);

        Trainer trainer = new()
        {
            ImagePath = uniqueFolderPath,
            Name = vm.Name,
            PositionId = vm.PositionId,
            Description= vm.Description
        };

        await _context.Trainers.AddAsync(trainer);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }



    public async Task<IActionResult> Delete(int id)
    {
        var deleteTrainer = await _context.Trainers.FindAsync(id);

        if (deleteTrainer is null)
        {
            return BadRequest();
        }

        _context.Trainers.Remove(deleteTrainer);

        string deletedImagePath = Path.Combine(_folderPath, deleteTrainer.ImagePath);

        ExtensionMethods.FileDelete(deletedImagePath);

        return RedirectToAction(nameof(Index));
    }




    public async Task<IActionResult> Update(int id)
    {
        await _sendPositionsViewBag();

        var updateTrainer = await _context.Trainers.FindAsync(id);

        if (updateTrainer is null)
        {
            return BadRequest();
        }

        TrainerUpdateVM vm = new()
        {
            Name = updateTrainer.Name,
            PositionId = updateTrainer.PositionId,
            Description= updateTrainer.Description
            
        };

        return View(vm);
    }


    [HttpPost]
    public async Task<IActionResult> Update(TrainerUpdateVM vm)
    {
        await _sendPositionsViewBag();

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var trainerUp = await _context.Trainers.AnyAsync(x => x.Id == vm.PositionId);

        if (!trainerUp)
        {
            ModelState.AddModelError("PositionId", "Bu id-e uygun position yoxdur");
        }

        if (!vm.ImagePath?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("ImagePath", "Sekliniz 2-mb dan artiq ola bilmez ala!");
            return View(vm);
        }

        if (!vm.ImagePath?.CheckType() ?? false)
        {
            ModelState.AddModelError("ImagePath", "Yalniz sekil formatinda data daxil ede bilersiniz!");
            return View(vm);
        }

        var updatedTrainer = await _context.Trainers.FindAsync(vm.Id);

        if (updatedTrainer != null)
        {
            return BadRequest();
        }

        updatedTrainer.Name = vm.Name;
        updatedTrainer.Description = vm.Description;
        updatedTrainer.PositionId = vm.PositionId;

        if (vm.ImagePath != null)
        {
            string newImagePath = await vm.ImagePath.FileUploadAsync(_folderPath);

            string oldImagePath = Path.Combine(_folderPath, updatedTrainer.ImagePath);

            ExtensionMethods.FileDelete(oldImagePath);

            updatedTrainer.ImagePath = newImagePath;
        }

        _context.Trainers.Update(updatedTrainer);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));

    }






















    private async Task _sendPositionsViewBag()
    {
        var positions = await _context.Positions.Select(p => new SelectListItem()
        {
            Value = p.Id.ToString(),
            Text = p.Name

        }).ToListAsync();
        ViewBag.Positions = positions;
    }
}