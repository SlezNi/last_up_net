using System.Linq;
using Microsoft.AspNetCore.Mvc;
using CombinedProject.Models;
using System.Collections.Generic;

namespace CombinedProject.Controllers
{
    public class UsersController : Controller
    {
        // Simple in-memory store (replace with DB context)
        private static List<User> _users = new List<User>
        {
            new User { Id = 1, Email = "admin@example.com", FullName = "Admin User", IsActive = true },
            new User { Id = 2, Email = "john@example.com", FullName = "John Doe", IsActive = true },
            new User { Id = 3, Email = "maria@example.com", FullName = "Maria Smith", IsActive = false }
        };

        public IActionResult Index()
        {
            return View(_users);
        }

        // GET: Users/Delete/5
        public IActionResult Delete(int id)
        {
            var u = _users.FirstOrDefault(x => x.Id == id);
            if (u == null) return NotFound();
            return View(u);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var u = _users.FirstOrDefault(x => x.Id == id);
            if (u != null)
            {
                _users.Remove(u);
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Users/ChangePassword/5
        public IActionResult ChangePassword(int id)
        {
            var u = _users.FirstOrDefault(x => x.Id == id);
            if (u == null) return NotFound();
            var vm = new ChangePasswordViewModel { UserId = u.Id, Email = u.Email };
            return View(vm);
        }

        // POST: Users/ChangePassword/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var u = _users.FirstOrDefault(x => x.Id == model.UserId);
            if (u == null) return NotFound();

            // Here we would update the password hash; for demo store a "Password" property
            u.Password = model.NewPassword;
            TempData["Message"] = "Password updated for user " + u.Email;
            return RedirectToAction(nameof(Index));
        }
    }
}
