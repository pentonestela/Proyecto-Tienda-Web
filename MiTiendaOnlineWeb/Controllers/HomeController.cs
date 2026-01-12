using Microsoft.AspNetCore.Mvc;
using MiTiendaOnlineEntities.Models;

namespace MiTiendaOnlineWeb.Controllers
{
    public class HomeController : Controller
    {
    public IActionResult Index()
{
    ViewData["Estetica"] = "Estética Estela";
    ViewData["Inicio"] = "Inicio";
    ViewData["Servicios"] = "Servicios";
    ViewData["Master"] = "Master Class y Cursos";
    ViewData["Folletos"] = "Folletos y libros";
    ViewData["Contacto"] = "Contáctanos";
    ViewData["Tienda"] = "Tienda";
    ViewData["Bienvenido"] = "Estética Estela";
    ViewData["Objetivo"] = "Tu belleza es nuestro objetivo";
    ViewData["QuienesSomos"] = "¿Quiénes Somos?";
    ViewData["Mision"] = "Profesionales Dedicados a Tu Bienestar Integral";
    ViewData["DescripcionMision"] = "En Estética Estela combinamos técnicas ancestrales con tecnología de vanguardia para ofrecerte una experiencia única de cuidado y rejuvenecimiento. Nuestro equipo de expertos certificados trabaja para resaltar tu belleza natural mediante tratamientos personalizados que cuidan de tu piel y tu autoestima .";

    return View();
}

        
        public IActionResult VideoPlayer()
        {
            var model = new VideoPlayerModel
            {
                PlayerId = "mainVideoPlayer",
                Sources = new List<VideoSource>
                {
                    new VideoSource { 
                        Url = Url.Content("/media/presentacion-1080.mp4"), 
                          Type = "video/mp4; codecs=avc1.4d002a,mp4a.40.2",
                        Quality = "1080p" 
                    },
                    new VideoSource { 
                        Url = Url.Content("/media/presentacion-720.mp4"), 
                          Type = "video/mp4; codecs=avc1.4d002a,mp4a.40.2", 
                        Quality = "720p" 
                    },
                    new VideoSource { 
                        Url = Url.Content("/media/presentacion-480.mp4"), 
                          Type = "video/mp4; codecs=avc1.4d002a,mp4a.40.2",
                        Quality = "480p" 
                    }
                }
            };
            return PartialView("_VideoPlayer", model);
        }
    
 
// Controlador/HomeController.cs

    public IActionResult CargarQuienesSomos()
    {
        ViewData["QuienesSomosPartial"] = "Nuestros Tratamientos";
        
        var tratamientos = new List<Tratamiento>
        {
            new Tratamiento 
            {
                Titulo = "Limpieza Facial Profesional",
                Descripcion = "Tratamiento completo de limpieza facial",
                ImagenUrl = "/images/limpieza-facial.jpg",
                Detalles = new List<string> 
                {
                    "Duración: 60 minutos",
                    "Incluye mascarilla hidratante",
                    "Recomendado mensualmente"
                }
            },
            new Tratamiento 
            {
                Titulo = "Masaje Relajante",
                Descripcion = "Terapia antiestrés con aceites esenciales",
                ImagenUrl = "/images/masaje-relajante.jpg",
                Detalles = new List<string>
                {
                    "Duración: 90 minutos",
                    "Incluye aromaterapia",
                    "Mejora la circulación"
                }
            }
        };

        return PartialView("_QuienesSomosPartial", tratamientos);
    }








}

}