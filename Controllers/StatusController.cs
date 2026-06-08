using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Atividades_WebApi_08_06.Controllers
{
    [ApiController]
    [Route("status")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult get()
        {
            return Ok("API Online");
        }

        [HttpPost]
        public IActionResult post()
        {
            return Created("", "Api Online feita");
        }
    }
}