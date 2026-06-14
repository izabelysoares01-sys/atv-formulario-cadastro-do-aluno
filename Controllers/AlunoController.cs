using Microsoft.AspNetCore.Mvc;
using SeuProjeto.Models;

namespace SeuProjeto.Controllers
{
    public class AlunoController : Controller
    {
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(Aluno aluno)
        {
            if (!ModelState.IsValid)
            {
                return View(aluno);
            }

            TempData["Sucesso"] = $"Aluno {aluno.Nome} cadastrado com sucesso!";
            return RedirectToAction("Cadastrar");
        }
    }
}
