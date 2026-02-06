using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Udemy1_Cv.Controllers
{
    public class ExperienceController : Controller
    {
        ExperienceManager em = new ExperienceManager(new EfExperienceRepository());
        public IActionResult Index()
        {
            var values = em.TGetList();
            return View(values);
        }
    }
}
