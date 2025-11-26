using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProvaSaep27.Data;
using ProvaSaep27.Models;

namespace ProvaSaep27.Controllers
{
    public class ProdutosController : Controller
    {
        private readonly AplicationDbcontext _context;

        public ProdutosController(AplicationDbcontext context)
        {
            _context = context;
        }

        public IActionResult Index(string search)
        {
            var produtos = _context.Produtos.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                produtos = produtos.Where(p => p.MaterialNome.Contains(search));

            return View(produtos.ToList());
        }

        public IActionResult Details(int id)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();

            return View(produto);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Produto produto)
        {
            if (ModelState.IsValid)
            {
                _context.Produtos.Add(produto);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(produto);
        }

        public IActionResult Edit(int id)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();

            return View(produto);
        }

        [HttpPost]
        public IActionResult Edit(Produto produto)
        {
            if (ModelState.IsValid)
            {
                _context.Produtos.Update(produto);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(produto);
        }

        public IActionResult Delete(int id)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();

            return View(produto);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();

            _context.Produtos.Remove(produto);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Entrada(int id, int quantidade)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();

            produto.Estoque += quantidade;
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Saida(int id, int quantidade)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();

            if (produto.Estoque < quantidade)
            {
                ModelState.AddModelError("", "Estoque insuficiente.");
                return View("Edit", produto);
            }

            produto.Estoque -= quantidade;
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}