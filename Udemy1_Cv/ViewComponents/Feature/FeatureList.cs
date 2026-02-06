using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Udemy1_Cv.ViewComponents.Feature
{
    public class FeatureList : ViewComponent
    {
        FeatureManager fm = new FeatureManager(new EfFeatureRepository());
        public IViewComponentResult Invoke()
        {
            var values = fm.TGetList();
            return View(values);
        }
    }
}
