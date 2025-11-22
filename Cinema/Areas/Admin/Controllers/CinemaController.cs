using Cinema.Areas.Customer.Controllers;
using Cinema.Models;
using Cinema.Repositories.IRepositories;
using Cinema.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Cinema.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CinemaController : Controller
    {
        
        private readonly IRepository<Cinema.Models.Cinema> _Repository;

        public CinemaController(IRepository<Cinema.Models.Cinema> Repository)
        {
            _Repository = Repository;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _Repository.GetAsync(tracked: false);

            return View(data.AsEnumerable());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Cinema.Models.Cinema cinema, IFormFile file)
        {
            if (file is not null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\assets\\img\\cinemaImage", fileName);


                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

                
                cinema.Image = fileName;
            }

            await _Repository.CreateAsync(cinema);
            await _Repository.CommitAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var data = await _Repository.GetOneAsync(e => e.Id == id);

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Cinema.Models.Cinema cinema, IFormFile? file)
        {
            var cinemaID = await _Repository.GetOneAsync(e => e.Id == cinema.Id, tracked: false);


            if (file is not null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\assets\\img\\cinemaImage", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\assets\\img\\cinemaImage", cinemaID.Image);

                if (System.IO.File.Exists(oldFilePath))
                    System.IO.File.Delete(oldFilePath);

                cinema.Image = fileName;
            }
            else
            {
                cinema.Image = cinemaID.Image;
            }

            _Repository.Update(cinema);
            await _Repository.CommitAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var data = await _Repository.GetOneAsync(e => e.Id == id);

            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\assets\\img\\cinemaImage", data.Image);

            if (System.IO.File.Exists(oldFilePath))
                System.IO.File.Delete(oldFilePath);

            _Repository.Delete(data);
            await _Repository.CommitAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}