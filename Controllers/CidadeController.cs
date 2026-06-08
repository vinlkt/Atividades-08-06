using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Atividades_WebApi_08_06.Controllers
{
    [ApiController]
    [Route("cidade")]
    public class CidadeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Caxias do Sul");
        }

        [HttpPost]
        public IActionResult post()
        {
            return Created("", "Cidades cadastrada.");
        }
    }
}