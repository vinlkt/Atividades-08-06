using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Atividades_WebApi_08_06.Controllers
{
    [ApiController]
    [Route("produto")]
    public class PordutoController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Lista de Produtos");
        }

        [HttpPost]
        public IActionResult post()
        {
            return Created("", "Lista de produtos cadastradas.");
        }
    }
}