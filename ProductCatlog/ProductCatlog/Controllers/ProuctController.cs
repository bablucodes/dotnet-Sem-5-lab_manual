using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProductCatlog.Controllers
{
    public class ProuctController : Controller
    {
        // GET: Prouct
        public ActionResult Index()
        {
            return View();
        }
    }
}