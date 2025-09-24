using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Redis_React_practice;
using Redis_React_practice.DataCash;
using Redis_React_practice.Models.Socks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Redis_React_practice.Controllers
{
    public class SocksController : Controller
    {
		private readonly ApplicationContext _context;
		private readonly ILookupCacheService _cacheService;



		public SocksController(ApplicationContext context, ILookupCacheService cacheService)
        {
            _context = context;           
            _cacheService = cacheService;
        }

        // GET: Socks
        public async Task<IActionResult> Index()
        {
            var socks = await _cacheService.GetSocksWithReferencesAsync();
				
            return View(socks);
				
			
           
        }

        // GET: Socks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sock = await _context.Socks
                .Include(s => s.ColorSock)
                .Include(s => s.Countrys)
                .Include(s => s.Material)
                .Include(s => s.SizeSocks)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sock == null)
            {
                return NotFound();
            }

            return View(sock);
        }

        // GET: Socks/Create
        public async Task<IActionResult> Create()
        {
			var colorsTask = _cacheService.GetColorSocksAsync();
			var countriesTask = _cacheService.GetCountrysAsync();
			var materialsTask = _cacheService.GetMaterialsAsync();
			var sizesTask = _cacheService.GetSizeSocksAsync();
            await Task.WhenAll(colorsTask,countriesTask,materialsTask,sizesTask);
			ViewData["ColorSockId"] = new SelectList(colorsTask.Result, "Id", "ColorName");
            ViewData["CountrysId"] = new SelectList(countriesTask.Result, "Id", "Name");
            ViewData["MaterialId"] = new SelectList(materialsTask.Result, "Id", "MaterialName");
            ViewData["SizeSocksId"] = new SelectList(sizesTask.Result, "Id", "Size");
            return View();
        }

        // POST: Socks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,CountrysId,SizeSocksId,MaterialId,ColorSockId")] Sock sock)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sock);
                await _context.SaveChangesAsync();
				await _cacheService.RemoveAsync("socks_with_references");
				return RedirectToAction(nameof(Index));
            }
			var colorsTask = _cacheService.GetColorSocksAsync();
			var countriesTask = _cacheService.GetCountrysAsync();
			var materialsTask = _cacheService.GetMaterialsAsync();
			var sizesTask = _cacheService.GetSizeSocksAsync();
			await Task.WhenAll(colorsTask, countriesTask, materialsTask, sizesTask);
			ViewData["ColorSockId"] = new SelectList(colorsTask.Result, "Id", "ColorName", sock.ColorSockId);
            ViewData["CountrysId"] = new SelectList(countriesTask.Result, "Id", "Name", sock.CountrysId);
            ViewData["MaterialId"] = new SelectList(materialsTask.Result, "Id", "MaterialName", sock.MaterialId);
            ViewData["SizeSocksId"] = new SelectList(sizesTask.Result, "Id", "Size", sock.SizeSocksId);
            return View(sock);
        }

        // GET: Socks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sock = await _context.Socks.FindAsync(id);
            if (sock == null)
            {
                return NotFound();
            }

			var colorsTask = _cacheService.GetColorSocksAsync();
			var countriesTask = _cacheService.GetCountrysAsync();
			var materialsTask = _cacheService.GetMaterialsAsync();
			var sizesTask = _cacheService.GetSizeSocksAsync();
			await Task.WhenAll(colorsTask, countriesTask, materialsTask, sizesTask);
			ViewData["ColorSockId"] = new SelectList(colorsTask.Result, "Id", "ColorName", sock.ColorSockId);
			ViewData["CountrysId"] = new SelectList(countriesTask.Result, "Id", "Name", sock.CountrysId);
			ViewData["MaterialId"] = new SelectList(materialsTask.Result, "Id", "MaterialName", sock.MaterialId);
			ViewData["SizeSocksId"] = new SelectList(sizesTask.Result, "Id", "Size", sock.SizeSocksId);
			return View(sock);
        }

        // POST: Socks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,CountrysId,SizeSocksId,MaterialId,ColorSockId")] Sock sock)
        {
            if (id != sock.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sock);
                    await _context.SaveChangesAsync();

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SockExists(sock.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
				await _cacheService.RemoveAsync("socks_with_references");
				return RedirectToAction(nameof(Index));
            }
            
			var colorsTask = _cacheService.GetColorSocksAsync();
			var countriesTask = _cacheService.GetCountrysAsync();
			var materialsTask = _cacheService.GetMaterialsAsync();
			var sizesTask = _cacheService.GetSizeSocksAsync();
			await Task.WhenAll(colorsTask, countriesTask, materialsTask, sizesTask);
			ViewData["ColorSockId"] = new SelectList(colorsTask.Result, "Id", "ColorName", sock.ColorSockId);
			ViewData["CountrysId"] = new SelectList(countriesTask.Result, "Id", "Name", sock.CountrysId);
			ViewData["MaterialId"] = new SelectList(materialsTask.Result, "Id", "MaterialName", sock.MaterialId);
			ViewData["SizeSocksId"] = new SelectList(sizesTask.Result, "Id", "Size", sock.SizeSocksId);
			return View(sock);
        }

        // GET: Socks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sock = await _context.Socks
                .Include(s => s.ColorSock)
                .Include(s => s.Countrys)
                .Include(s => s.Material)
                .Include(s => s.SizeSocks)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sock == null)
            {
                return NotFound();
            }

            return View(sock);
        }

        // POST: Socks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sock = await _context.Socks.FindAsync(id);
            if (sock != null)
            {
                _context.Socks.Remove(sock);
            }

            await _context.SaveChangesAsync();
            await _cacheService.RemoveAsync("socks_with_references");
			return RedirectToAction(nameof(Index));
        }

        private bool SockExists(int id)
        {
            return _context.Socks.Any(e => e.Id == id);
        }

	}
}
