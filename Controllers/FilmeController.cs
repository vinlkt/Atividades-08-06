using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Atividades_WebApi_08_06.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmeController : ControllerBase
    {
        public static List<Filme> Filmes = new List<Filme>();

        [HttpPost]
        public IActionResult post()
        {
            Filmes.Add(new Filme { Titulo = "Hobbit", Genero = "", Duracao = 1 });

            return Created("", "Filmes adicionados");
        }

        [HttpGet]
        public IActionResult get()
        {
            return Ok(Filmes);
        }
    }
}