using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjetWebGestionCommandes.Data;
using ProjetWebGestionCommandes.Models;

namespace ProjetWebGestionCommandes.Controllers
{
    public class OrdersController : Controller
    {
        private readonly NorthwindContext _context;

        public OrdersController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Orders
        public async Task<IActionResult> Index(string recher)
        {
            // C'est cette ligne que vous devez activer/modifier
            var ordersQuery = _context.Orders
                                      .Include(o => o.Customer); // AJOUTEZ CETTE LIGNE

            // Ensuite, appliquez votre filtre de recherche sur ordersQuery
            var resutlat = await ordersQuery.Where(x => x.CustomerId == recher || x.OrderId.ToString() == recher || recher == null)
                                            .ToListAsync();

            return View(resutlat);
        }
        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }
            // >>>>>>>>>>>>>>>>> LA MODIFICATION À FAIRE EST ICI <<<<<<<<<<<<<<<<<
            // Nous ajoutons .Include(od => od.Product)
            ViewData["productList"] = await _context.OrderDetails
                                                    .Include(od => od.Product) // <<<<<<<<<<<< AJOUTEZ CETTE LIGNE
                                                    .Where(od => od.OrderId == id)
                                                    .ToListAsync();

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            OrderManager.order = new Order();
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId");
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId");
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId");
            return View();
        }

        // POST: Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Add(order);
                await _context.SaveChangesAsync();
                OrderManager.order = order;
                return RedirectToAction("AjoutProd");
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", order.ShipVia);
            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", order.ShipVia);
            // >>>>>>>>>>>>>>>>> LA MÊME MODIFICATION POUR L'ACTION EDIT <<<<<<<<<<<<<<<<<
            ViewData["productList"] = await _context.OrderDetails
                                                    .Include(od => od.Product) // <<<<<<<<<<<< AJOUTEZ CETTE LIGNE ICI AUSSI
                                                    .Where(od => od.OrderId == id)
                                                    .ToListAsync();
            return View(order);
        }

        // POST: Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (id != order.OrderId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.OrderId))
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
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", order.ShipVia);
            return View(order);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Orders == null)
            {
                return Problem("Entity set 'NorthwindContext.Orders' is null.");
            }

            // 1. Trouver la commande à supprimer
            var order = await _context.Orders.FindAsync(id);

            if (order != null)
            {
                // 2. Trouver TOUS les OrderDetails (produits de la commande) associés à cette commande
                // Nous utilisons .Where() pour filtrer par l'ID de la commande
                // et .ToListAsync() pour exécuter la requête et obtenir la liste des détails.
                var orderDetails = await _context.OrderDetails
                                               .Where(od => od.OrderId == id)
                                               .ToListAsync();

                // 3. Si des détails de commande existent, les supprimer en premier
                if (orderDetails.Any()) // Vérifie si la liste des détails n'est pas vide
                {
                    _context.OrderDetails.RemoveRange(orderDetails); // Marque tous ces détails pour suppression
                }

                // 4. Ensuite, et seulement ensuite, marquer la commande elle-même pour suppression
                _context.Orders.Remove(order);
            }

            // 5. Sauvegarder TOUTES les modifications dans la base de données.
            // Entity Framework Core gérera l'ordre des suppressions (d'abord les enfants, puis le parent).
            await _context.SaveChangesAsync();

            // Rediriger vers la liste des commandes après la suppression
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
          return (_context.Orders?.Any(e => e.OrderId == id)).GetValueOrDefault();
        }


        public IActionResult AjoutProd()
        {
            if (OrderManager.order == null)
                return NotFound();

            ViewData["ProductId"] = new SelectList(_context.Products, "ProductId", "ProductName");

            // >>>>>>>>>>>>>>>>>> AJOUTEZ CETTE LIGNE <<<<<<<<<<<<<<<<<<<<
            ViewBag.OrderId = OrderManager.order.OrderId;
            // Cette ligne met l'ID de la commande en cours (stockée dans OrderManager.order)
            // dans le ViewBag, rendant cet ID disponible dans la vue AjoutProd.cshtml.

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjoutProd([Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail orderDetail)
        {
            if (orderDetail != null)
            {
                orderDetail.OrderId = OrderManager.order.OrderId;
                _context.Add(orderDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction("AjoutProd");
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "ProductId", "ProductName", orderDetail.ProductId);
            return View(orderDetail);
        }
        public IActionResult Terminer()
        {
            var result = _context.OrderDetails.FirstOrDefault(od => od.OrderId == OrderManager.order.OrderId);
            if(result == null)
            {
                return RedirectToAction("AjoutProd");
            }
            return RedirectToAction("Index");
        }

        public IActionResult EditProd(int OrderId, int ProductId)
        {
            var product = _context.OrderDetails.FirstOrDefault(od => od.OrderId == OrderId && od.ProductId == ProductId);

            ViewData["product"] = product;
            ViewData["productName"] = _context.Products.FirstOrDefault(p => p.ProductId == product.ProductId).ProductName;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EditProd(int ? id, [Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail orderDetail)
        {
            if (orderDetail != null)
            {
                _context.OrderDetails.Update(orderDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction("Edit", "Orders", new { id = orderDetail.OrderId });
            }
            return View(orderDetail);

        }

    }
}
