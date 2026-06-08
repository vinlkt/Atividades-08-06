using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Atividades_WebApi_08_06.Controllers
{
    [ApiController]
    [Route("times")]
    public class TimeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Juventude, Internacional e Gremio");
        }

        [HttpPost]
        public IActionResult post()
        {
            return Created("", "Times cadastrados.");
        }
    }
}