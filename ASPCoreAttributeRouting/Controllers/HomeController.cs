using Microsoft.AspNetCore.Mvc;

namespace ASPCoreAttributeRouting.Controllers
{
    [Route("[controller]/[action]")] //Using token as route
    public class HomeController : Controller
    {
        //[Route("")]
        //[Route("Home")]
        //[Route("Home/Index")]
        [Route("~/")]
        [Route("~/Home")] 
        public IActionResult Index()
        {
            return View();
        }
        //[Route("Home/About")]
        public IActionResult About()
        {
            return View();
        }
        //[Route("Home/Details/{id?}")] // Optional parameter 'id' can be omitted in the URL then default value(0) will be print.
        //public int Details(int id)
        //{
        //    return id;
        //}

        //Using nullable int to allow for optional parameter
        //[Route("Home/Details/{id?}")]
        [Route("{id?}")]
        public int Details(int? id) // Nullable int allows the parameter to be optional
        {
            // If id is null, return a default value (e.g., 1)
            // Using null-coalescing operator to provide a default value if id is null
        
                return id ?? 1; // Default to 1 if id is null. '??'-> Null-coalescing operator
        }
    }
}
