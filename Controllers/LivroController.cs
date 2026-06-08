using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Atividades_WebApi_08_06.Controllers
{
    [ApiController]
    [Route("livro")]
    public class LivroController : ControllerBase
    {
        [HttpGet]
        public IActionResult get()
        {
            return Ok("Clean Code, Dom Casmurro e O Hobbit");
        }

        [HttpPost]
        public IActionResult post()
        {
            return Created("", "Livros cadastrados.");
        }
    }
}