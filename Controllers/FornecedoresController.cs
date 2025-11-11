using Mercadinho.Data;
using Mercadinho.Models;
using Microsoft.AspNetCore.Mvc;

namespace Mercadinho.Controllers
{
    public class FornecedoresController : Controller
    {
        private readonly AppDbContext _context;

        public FornecedoresController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var fornecedores = _context.Fornecedores.ToList();
            return View(fornecedores);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Fornecedor fornecedor)
        {
            if (ModelState.IsValid)
            {
                _context.Fornecedores.Add(fornecedor);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(fornecedor);
        }

        public IActionResult Edit(int id)
        {
            var fornecedor = _context.Fornecedores.Find(id);
            if (fornecedor == null)
                return NotFound();
            return View(fornecedor);
        }

        [HttpPost]
        public IActionResult Edit(Fornecedor fornecedor)
        {
            if (ModelState.IsValid)
            {
                _context.Fornecedores.Update(fornecedor);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(fornecedor);
        }

        public IActionResult Delete(int id)
        {
            var fornecedor = _context.Fornecedores.Find(id);
            return View(fornecedor);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var fornecedor = _context.Fornecedores.Find(id);

            _context.Fornecedores.Remove(fornecedor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
