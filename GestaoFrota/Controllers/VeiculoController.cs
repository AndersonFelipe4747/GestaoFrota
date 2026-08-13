using GestaoFrota.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestaoFrota.Controllers
{
    public class VeiculoController : Controller
    {
      
        public IActionResult Cadastrar()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult Cadastrar(Veiculo veiculo)
        {
            return Content($"Veículo '{veiculo.Modelo}' (Placa: {veiculo.Placa}) recebido com sucesso!");
        }
    }
}