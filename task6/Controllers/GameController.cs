using Microsoft.AspNetCore.Mvc;
using task6.Models;

namespace task6.Controllers
{
    public class GameController : Controller
    {
        private static TicTacToe game = new();

        public IActionResult Index()
        {
            return View(game);
        }

        [HttpPost]
        public IActionResult Move(int index)
        {
            game.MakeMove(index);
            return View("Index", game);
        }

        [HttpPost]
        public IActionResult Restart()
        {
            game = new TicTacToe();
            return RedirectToAction("Index");
        }
    }
}
