using Demo_WebAPI01.Services;
using Microsoft.AspNetCore.Mvc;

namespace Demo_WebAPI01.Controllers
{
    [Route("api/[controller]")] // il utilise "Message" comme nom de route,car c'est le nom du Controller
    [ApiController]

    public class ProductController : ControllerBase
    {
        private ProductService _productService=new ProductService();
    }
    //Todo faire le méthode pour envouyer la liste les produits
    //Todo faire la méthode pour envoyer un produit via son Id
}
