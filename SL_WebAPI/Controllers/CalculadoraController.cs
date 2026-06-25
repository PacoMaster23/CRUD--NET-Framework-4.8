using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SL_WebAPI.Controllers
{
    [RoutePrefix("api")]
    public class CalculadoraController : ApiController
    {
        [HttpGet]
        [Route("Suma/{numero1}/{numero2}")]
        public IHttpActionResult Suma(int? numero1, int? numero2)
        {

            return Content(HttpStatusCode.OK, numero1 + numero2);
        }

        [HttpGet]
        [Route("Resta/{numero1}/{numero2}")]

        public IHttpActionResult Resta (int numero1, int numero2)
        {
            return Content(HttpStatusCode.OK, numero1 - numero2);

        }

        [HttpGet]
        [Route("Multiplicacion/{numero1}/{numero2}")]

        public IHttpActionResult Multiplicacion(int numero1, int numero2)
        {
            return Content(HttpStatusCode.OK, numero1  *  numero2);

        }

        [HttpGet]
        [Route("Division/{numero1}/{numero2}")]

        public IHttpActionResult Division (int numero1, int numero2)
        {
            return Content(HttpStatusCode.OK, numero1 / numero2);
        }

    }
}
