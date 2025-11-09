using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Task_Management.Data;
using Task_Management.Models;

namespace Task_Management.Controllers
{
    public class TaskController : Controller
    {
        private readonly AppDbContext _context;
        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var tasks=_context.TaskItems.ToList();
            return View(tasks);
        }
        [HttpGet]
        public IActionResult Create()
        {
            var newItem = new TaskItem()
            {
                Id = _context.TaskItems.Count()+1
            };
            return View(newItem);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TaskItem taskItem)
        {
            if (ModelState.IsValid)
            {
                _context.TaskItems.Add(taskItem);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(taskItem);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var task = _context.TaskItems.FirstOrDefault((existing) => existing.Id == id);
            if (task == null) return NotFound();
            return View(task);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TaskItem task)
        {
            if (ModelState.IsValid)
            {
                _context.TaskItems.Update(task);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(task);
        }
        public IActionResult Delete(int id)
        {
            var existingTask = _context.TaskItems.FirstOrDefault((item) => item.Id == id);
            if (existingTask == null) return NotFound();
            return View(existingTask);
        }
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDelete(int id)
        {
            var existingTask = _context.TaskItems.FirstOrDefault((item) => item.Id == id);
            if (existingTask == null) return NotFound();
            if (existingTask != null)
            {
                _context.TaskItems.Remove(existingTask);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(existingTask);
        }
        public IActionResult Details(int id)
        {
            var existingTask = _context.TaskItems.FirstOrDefault((item) => item.Id == id);
            if (existingTask == null) return NotFound();
            return View(existingTask);
        }
    }
}
