using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebChat.Data;
using WebChat.Models;

namespace WebChat
{
    [Authorize(Roles = "Admin")]
    public class ChatHistoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChatHistoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ChatHistory
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.ChatHistories.Include(c => c.Receiver).Include(c => c.Sender);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: ChatHistory/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chatHistory = await _context.ChatHistories
                .Include(c => c.Receiver)
                .Include(c => c.Sender)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chatHistory == null)
            {
                return NotFound();
            }

            return View(chatHistory);
        }

        // GET: ChatHistory/Create
        public IActionResult Create()
        {
            ViewData["ReceiverId"] = new SelectList(_context.Users, "Id", "Id");
            ViewData["SenderId"] = new SelectList(_context.Users, "Id", "Id");
            return View();
        }

        // POST: ChatHistory/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SenderId,ReceiverId,Message,SentTime,IsSeen")] ChatHistory chatHistory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chatHistory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReceiverId"] = new SelectList(_context.Users, "Id", "Id", chatHistory.ReceiverId);
            ViewData["SenderId"] = new SelectList(_context.Users, "Id", "Id", chatHistory.SenderId);
            return View(chatHistory);
        }

        // GET: ChatHistory/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chatHistory = await _context.ChatHistories.FindAsync(id);
            if (chatHistory == null)
            {
                return NotFound();
            }
            ViewData["ReceiverId"] = new SelectList(_context.Users, "Id", "Id", chatHistory.ReceiverId);
            ViewData["SenderId"] = new SelectList(_context.Users, "Id", "Id", chatHistory.SenderId);
            return View(chatHistory);
        }

        // POST: ChatHistory/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SenderId,ReceiverId,Message,SentTime,IsSeen")] ChatHistory chatHistory)
        {
            if (id != chatHistory.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chatHistory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChatHistoryExists(chatHistory.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReceiverId"] = new SelectList(_context.Users, "Id", "Id", chatHistory.ReceiverId);
            ViewData["SenderId"] = new SelectList(_context.Users, "Id", "Id", chatHistory.SenderId);
            return View(chatHistory);
        }

        // GET: ChatHistory/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chatHistory = await _context.ChatHistories
                .Include(c => c.Receiver)
                .Include(c => c.Sender)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chatHistory == null)
            {
                return NotFound();
            }

            return View(chatHistory);
        }

        // POST: ChatHistory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chatHistory = await _context.ChatHistories.FindAsync(id);
            if (chatHistory != null)
            {
                _context.ChatHistories.Remove(chatHistory);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChatHistoryExists(int id)
        {
            return _context.ChatHistories.Any(e => e.Id == id);
        }
    }
}
