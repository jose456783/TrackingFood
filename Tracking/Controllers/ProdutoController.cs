using Azure.Core;
using Microsoft.AspNetCore.Mvc;

using Tracking.Entity;
using Tracking.Models;
using Tracking.Repositories;

namespace Tracking.Controllers
{
    public class ProdutoController : Controller
    {
        private readonly IProduto _context;

        public ProdutoController(IProduto context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<ProdutoRastreabilidade> produtos = await _context.GetProdutosAsync();
            return View(produtos);
        }

        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Criar(ProdutoRastreabilidade request)
        {
            if (ModelState.IsValid == false)
            {
                return View(request);
            }

            
            var produto = new Produto(request);
            await _context.AddProdutoAsync(request);
           

            return RedirectToAction("index");

        }

        public async Task<IActionResult> Editar(int id)
        {
            ProdutoRastreabilidade produtos = await _context.GetProdutoByIdAsync(id);
            return View(produtos);
        }


        [HttpPost]
        public async Task<IActionResult> Alterar(ProdutoUpdate request)
        {
            var produto = new ProdutoRastreabilidade
            {
                Id = request.Id,
                DataRegistro = request.DataRegistro,
                NomeProduto = request.NomeProduto,
                NomeFornecedor = request.NomeFornecedor,
                OrgaoFiscalizador = request.OrgaoFiscalizador

            };

            await _context.UpdateProdutoAsync(produto);
            return RedirectToAction("Index");

        }

        public async Task<IActionResult> ApagarConfirmacao(int id)
        {
            ProdutoRastreabilidade produtos = await _context.GetProdutoByIdAsync(id);
            return View(produtos);
        }

        [HttpPost]
        public async Task<IActionResult> ApagarProduto(int id)
        {
            await _context.DeleteProdutoAsync(id);
            return RedirectToAction("Index");
        }

       

    }
}
