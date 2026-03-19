using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using uidfghdfg8df98h.Models;

namespace uidfghdfg8df98h.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private static List<Student> studentList = new List<Student>();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Demo1()
        {
            return View();
        }

        public IActionResult Demo2()
        {
            return View();
        }

        public IActionResult Demo3()
        {
            return View();
        }

        public IActionResult Demo4()
        {
            return View();
        }

        public IActionResult Demo5()
        {
            return View();
        }

        public IActionResult Demo6()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Demo6(string studentName, string course)
        {
            Student newStudent = new Student()
            {
                StudentName = studentName,
                Course = course
            };

            studentList.Add(newStudent);

            return View(studentList);
        }







        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
