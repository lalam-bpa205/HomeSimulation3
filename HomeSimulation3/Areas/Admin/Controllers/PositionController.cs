using HomeSimulation3.Areas.Admin.ViewModels.Position;
using HomeSimulation3.DAL.Context;
using HomeSimulation3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HomeSimulation3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _db;
        public PositionController(AppDbContext db)
        {
            _db = db;
        }
        public  async Task<IActionResult> Index()
        {
            List<Position> positions = await _db.Positions.ToListAsync();
            return View(positions);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(CreatePositionVM positionVM)
        {
            if(!ModelState.IsValid) return View(positionVM);
            Position position = new Position()
            {
                Name=positionVM.Name,
            };
            await _db.Positions.AddAsync(position);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult>Delete(int? id)
        {
            if (id is null) return NotFound();
            Position? position = await _db.Positions.FindAsync(id);
            if(position is null) return NotFound();
            position.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult>Restore(int? id)
        {
            if(id is null) return NotFound();
            Position? position = await _db.Positions.FindAsync(id);
            if (position is null) return NotFound();
            position.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult>Update(int? id)
        {
            if (id is null) return NotFound();
            Position? position = await _db.Positions.FindAsync(id);
            if (position is null) return NotFound();
            UpdatePositionVM positionVM = new UpdatePositionVM()
            {
                Name=position.Name,
                Id=position.Id,
            };
            return View(positionVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdatePositionVM positionVM)
        {
            if (!ModelState.IsValid) return View(positionVM);
            Position? oldPosition = await _db.Positions.FindAsync(positionVM.Id);
            if (oldPosition is null) return NotFound();
            oldPosition.Name=positionVM.Name;
            oldPosition.Id=positionVM.Id;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
