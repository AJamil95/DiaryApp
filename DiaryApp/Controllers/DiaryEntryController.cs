using DiaryApp.Data;
using DiaryApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DiaryApp.Controllers
{
    public class DiaryEntryController : Controller
    {
        private readonly ApplicationDbContext _db;

        public DiaryEntryController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<DiaryEntry> objDiaryEntriesList = _db.DiaryEntries.ToList();
            return View(objDiaryEntriesList);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(DiaryEntry diaryEntry)
        {
            _db.DiaryEntries.Add(diaryEntry);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            var diaryEntry = _db.DiaryEntries.Find(id);
            return View(diaryEntry);
        }

        [HttpPost]
        public IActionResult Edit(DiaryEntry diaryEntry)
        {
            _db.DiaryEntries.Update(diaryEntry);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            var diaryEntry = _db.DiaryEntries.Find(id);
            return View(diaryEntry);
        }

        [HttpPost]
        public IActionResult Delete(DiaryEntry diaryEntry)
        {
            _db.DiaryEntries.Remove(diaryEntry);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
