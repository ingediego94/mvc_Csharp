using Microsoft.AspNetCore.Mvc;
using nuevoMvc_Csharp.Models;

namespace nuevoMvc_Csharp.Controllers;

public class UserController : Controller
{
    public IActionResult Index()
    {
        List<User> users = new List<User>
        {
            new User{Id = 1, Name = "Diego", Email = "diego@gmail.com"},
            new User{Id = 2, Name = "Camila", Email = "cami@gmail.org"},
            new User{Id = 3, Name = "David", Email = "davis@gmail.io"},
            new User{Id = 4, Name = "Ana", Email = "anita@gmail.riwi"},
            new User{Id = 5, Name = "Juanes", Email = "juanchito@alk.org"}
        };
        
        return View(users);
    }
}