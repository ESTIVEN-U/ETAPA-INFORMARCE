using System.Collections.Generic;
using System.Web.Mvc;
using etapa_de_informarse.Models;

namespace etapa_de_informarse.Controllers
{
    public class CategoriaController : Controller
    {
        public ActionResult Index()
        {
            List<Categoria> lista = new List<Categoria>();

            lista.Add(new Categoria { Id = 1, Nombre = "Ropa", Descripcion = "Camisas" });
            lista.Add(new Categoria { Id = 2, Nombre = "Zapatos", Descripcion = "Tenis" });
            lista.Add(new Categoria { Id = 3, Nombre = "Accesorios", Descripcion = "Gorras" });

            return View(lista);
        }
    }
}