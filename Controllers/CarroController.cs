using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Atividades_WebApi_08_06.Controllers
{
    [ApiController]
    [Route("carros")]
    public class CarroController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Lista de carros disponíveis");
        }

        [HttpPost]
        public IActionResult post()
        {
            return Created("", "Lista de alunos cadastrada.");
        }
    }
}