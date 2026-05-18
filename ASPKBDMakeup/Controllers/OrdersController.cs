//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using ASPKBDMakeup.Data;
//using ASPKBDMakeup.Models;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;

//namespace ASPKBDMakeup.Controllers
//{
//    [Authorize]
//    public class OrdersController : Controller
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly UserManager<Customer> _userManager;

//        public OrdersController(ApplicationDbContext context, UserManager<Customer> userManager)
//        {
//            _context = context;
//            _userManager = userManager;
//        }

//        // GET: Orders (ADMIN sees all, USER sees only theirs)
//        public async Task<IActionResult> Index()
//        {
//            var query = _context.Orders
//                .Include(o => o.Products)
//                .Include(o => o.Customers)
//                .AsQueryable();

//            if (!User.IsInRole("Admin"))
//            {
//                var userId = _userManager.GetUserId(User);

//                query = query.Where(o => o.CustomerId == userId);
//            }

//            var orders = await query.ToListAsync();

//            return View(orders);
//        }

//        // GET: Details (security check included)
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null) return NotFound();

//            var order = await _context.Orders
//                .Include(o => o.Products)
//                .Include(o => o.Customers)
//                .FirstOrDefaultAsync(o => o.Id == id);

//            if (order == null) return NotFound();

//            if (!User.IsInRole("Admin") && order.CustomerId != _userManager.GetUserId(User))
//                return Forbid();

//            return View(order);
//        }

//        // GET: Create
//        public IActionResult Create()
//        {
//            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name");
//            return View();
//        }

//        // POST: Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("ProductId,Quantity")] Order order)
//        {
//            order.RegisteredOn = DateTime.Now;
//            order.CustomerId = _userManager.GetUserId(User);

//            if (ModelState.IsValid)
//            {
//                _context.Add(order);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }

//            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", order.ProductId);
//            return View(order);
//        }

//        // GET: Edit (only admin or owner)
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var order = await _context.Orders.FindAsync(id);
//            if (order == null) return NotFound();

//            if (!User.IsInRole("Admin") && order.CustomerId != _userManager.GetUserId(User))
//                return Forbid();

//            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", order.ProductId);

//            return View(order);
//        }

//        // POST: Edit
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductId,Quantity,CustomerId,RegisteredOn")] Order order)
//        {
//            if (id != order.Id)
//                return NotFound();

//            if (!User.IsInRole("Admin") && order.CustomerId != _userManager.GetUserId(User))
//                return Forbid();

//            if (ModelState.IsValid)
//            {
//                _context.Update(order);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }

//            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", order.ProductId);
//            return View(order);
//        }

//        // GET: Delete
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null) return NotFound();

//            var order = await _context.Orders
//                .Include(o => o.Products)
//                .Include(o => o.Customers)
//                .FirstOrDefaultAsync(o => o.Id == id);

//            if (order == null) return NotFound();

//            if (!User.IsInRole("Admin") && order.CustomerId != _userManager.GetUserId(User))
//                return Forbid();

//            return View(order);
//        }

//        // POST: Delete
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var order = await _context.Orders.FindAsync(id);

//            if (order == null)
//                return NotFound();

//            if (!User.IsInRole("Admin") && order.CustomerId != _userManager.GetUserId(User))
//                return Forbid();

//            _context.Orders.Remove(order);
//            await _context.SaveChangesAsync();

//            return RedirectToAction(nameof(Index));
//        }
//    }
//}



using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASPKBDMakeup.Data;
using ASPKBDMakeup.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace ASPKBDMakeup.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Customer> _userManager;

        public OrdersController(ApplicationDbContext context, UserManager<Customer> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var query = _context.Orders
                .Include(o => o.Products)
                .Include(o => o.Customers)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                var userId = _userManager.GetUserId(User);
                query = query.Where(o => o.CustomerId == userId);
            }

            return View(await query.ToListAsync());
        }

        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders
                .Include(o => o.Products)
                .Include(o => o.Customers)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            if (!User.IsInRole("Admin") && order.CustomerId != _userManager.GetUserId(User))
                return Forbid();

            return View(order);
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name");
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,Quantity")] Order order)
        {
            order.RegisteredOn = DateTime.Now;
            order.CustomerId = _userManager.GetUserId(User);

            // 🔥 HARD RULE: quantity must be at least 1
            if (order.Quantity < 1)
            {
                ModelState.AddModelError("Quantity", "Минималното количество е 1");
            }

            if (ModelState.IsValid)
            {
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", order.ProductId);
            return View(order);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            if (!User.IsInRole("Admin") && order.CustomerId != _userManager.GetUserId(User))
                return Forbid();

            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", order.ProductId);

            return View(order);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductId,Quantity,CustomerId,RegisteredOn")] Order order)
        {
            if (id != order.Id) return NotFound();

            if (!User.IsInRole("Admin") && order.CustomerId != _userManager.GetUserId(User))
                return Forbid();

            if (ModelState.IsValid)
            {
                _context.Update(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", order.ProductId);
            return View(order);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders
                .Include(o => o.Products)
                .Include(o => o.Customers)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            if (!User.IsInRole("Admin") && order.CustomerId != _userManager.GetUserId(User))
                return Forbid();

            return View(order);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null) return NotFound();

            if (!User.IsInRole("Admin") && order.CustomerId != _userManager.GetUserId(User))
                return Forbid();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
