using Microsoft.AspNetCore.Mvc;
using GameShop.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace GameShop.Controllers
{
    public class CarrinhoController : Controller
    {
        private const string ChaveSessao = "Carrinho";

        private List<ItemCarrinho> ObterCarrinho()
        {
            var json = HttpContext.Session.GetString(ChaveSessao);

            if (string.IsNullOrEmpty(json))
            {
                return new List<ItemCarrinho>();
            }

            return JsonSerializer.Deserialize<List<ItemCarrinho>>(json) ?? new List<ItemCarrinho>();
        }

        private void GuardarCarrinho(List<ItemCarrinho> carrinho)
        {
            var json = JsonSerializer.Serialize(carrinho);
            HttpContext.Session.SetString(ChaveSessao, json);
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Carrinho";
            var carrinho = ObterCarrinho();
            return View(carrinho);
        }

        [HttpPost]
        public IActionResult Adicionar(int id, string titulo, string preco, string imagemUrl)
        {
            var carrinho = ObterCarrinho();

            // Converte o preço garantindo que aceita "." como separador decimal
            decimal precoConvertido = decimal.Parse(preco, System.Globalization.CultureInfo.InvariantCulture);

            var itemExistente = carrinho.FirstOrDefault(i => i.JogoId == id);

            if (itemExistente != null)
            {
                itemExistente.Quantidade++;
            }
            else
            {
                carrinho.Add(new ItemCarrinho
                {
                    JogoId = id,
                    Titulo = titulo,
                    Preco = precoConvertido,
                    ImagemUrl = imagemUrl,
                    Quantidade = 1
                });
            }

            GuardarCarrinho(carrinho);
            return RedirectToAction("Index");
        }

        public IActionResult Remover(int id)
        {
            var carrinho = ObterCarrinho();
            var item = carrinho.FirstOrDefault(i => i.JogoId == id);

            if (item != null)
            {
                carrinho.Remove(item);
                GuardarCarrinho(carrinho);
            }

            return RedirectToAction("Index");
        }

        public IActionResult Aumentar(int id)
        {
            var carrinho = ObterCarrinho();
            var item = carrinho.FirstOrDefault(i => i.JogoId == id);
            if (item != null) item.Quantidade++;
            GuardarCarrinho(carrinho);
            return RedirectToAction("Index");
        }

        public IActionResult Diminuir(int id)
        {
            var carrinho = ObterCarrinho();
            var item = carrinho.FirstOrDefault(i => i.JogoId == id);
            if (item != null)
            {
                item.Quantidade--;
                if (item.Quantidade <= 0) carrinho.Remove(item);
            }
            GuardarCarrinho(carrinho);
            return RedirectToAction("Index");
        }

        public IActionResult Limpar()
        {
            HttpContext.Session.Remove(ChaveSessao);
            return RedirectToAction("Index");
        }
    }
}