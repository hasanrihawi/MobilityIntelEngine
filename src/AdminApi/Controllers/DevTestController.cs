using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace AdminApi.Controllers
{
    public class DevTestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}