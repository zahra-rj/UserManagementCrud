using cruduserexe.Data;
using cruduserexe.Models;
using cruduserexe.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace cruduserexe.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int page=1)
        {
            int pagesize = 3;

            int totalusers = _context.Users.Count();
            var users = _context.Users.OrderBy(u => u.Id).Skip((page - 1) * pagesize).Take(pagesize).ToList();

            var model = new UserIndexViewModel(users, page, (int)Math.Ceiling(totalusers / (double)pagesize));
            return View(model);
        }



        public IActionResult Create()

        {
            var user = new User();
            return View(user);
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {


                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(user);
        }

        public IActionResult Update(int Id)
        {
            var users = _context.Users.FirstOrDefault(u => u.Id == Id);
            return View(users);
        }

        [HttpPost]
        public IActionResult Update(User user)
        {
            var users = _context.Users.FirstOrDefault(u => u.Id == user.Id);
            users.Name = user.Name;
            users.Age = user.Age;
            users.PhoneNumber = user.PhoneNumber;
            users.Email = user.Email;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult Delete(int Id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == Id);
            _context.Users.Remove(user);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
