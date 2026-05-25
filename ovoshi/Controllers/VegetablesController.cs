using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using ovoshi.Models;
using System.Linq;

namespace ovoshi.Controllers
{
    public class VegetablesController : Controller
    {
        private List<Vegetable> GetVegetables()
        {
            return new List<Vegetable>
            {
                new Vegetable { Id = 1, Name = "Картофель" },
                new Vegetable { Id = 2, Name = "Морковь" },
                new Vegetable { Id = 3, Name = "Лук" },
                new Vegetable { Id = 4, Name = "Капуста" },
                new Vegetable { Id = 5, Name = "Свекла" },
                new Vegetable { Id = 6, Name = "Ананас" }
            };

        }
        
        public ActionResult FirstViewMethod()
        {
            var veggies = GetVegetables();
            return View(veggies);
        }
        public ActionResult SecondViewMethod()
        {

            
           var veggies = GetVegetables().OrderBy(v => v.Name).ToList(); //сорт по алфавиту.

            return View(veggies);
        }
        public ActionResult ThirdViewMethod()
        {
 

            
            var veggies = GetVegetables().GroupBy(v => v.Name.Substring(0, 1)).ToList(); //gruppiryet ovoshi po 1 bykve

            return View(veggies);
        }
    }
}   