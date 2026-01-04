using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointmentSystem.Controllers
{
    public class AppointmentController : Controller
    {
        // GET: /Appointment
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Appointment/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: /Appointment/List
        public IActionResult List()
        {
            return View();
        }

        // GET: /Appointment/Edit
        public IActionResult Edit()
        {
            return View();
        }
    }
}
