using Demo_WebAPI01.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo_WebAPI01.Controllers
{
    [Route("api/[controller]")] // il utilise "Message" comme nom de route,car c'est le nom du Controller
    [ApiController]
    public class MessageController : ControllerBase
    {

        [HttpGet]
        public IActionResult MessageOfDay()
          {
            //TRAITEMENT...
           string msg=$"Bonjour, nous sommes le {DateTime.Today.ToShortDateString()}";
            //réponse du endpoint
            //renvoyer le status http adapté (ok-200)
            //Donnée formatée avec le Dto désiré
            return Ok(new MessageResponseDTo()
            {
                Message=msg
            });
        }
        //(GET)/api/message/hello
        [HttpGet("hello")]

        public IActionResult SayHello()
        {
            return Ok(new MessageResponseDTo()
            {
                Message = "Hello World"
            });
            
       }

    }
}
