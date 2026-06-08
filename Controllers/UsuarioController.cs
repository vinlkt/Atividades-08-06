using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Atividades_WebApi_08_06.Controllers
{
    [ApiController]
    [Route("usuario")]
    public class UsuarioController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var usuario = new
            {
                nome = "Vini",
                idade = 16
            };

            return Ok(usuario);
        }

        [HttpPost]
        public IActionResult post()
        {
            var usuario = new
            {
                nome = "Vini",
                idade = 16
            };

            return Created("", usuario);
        }
    }
}