using DungeonGame.Controllers;
using DungeonGame.Models;

namespace DungeonGame
{
    internal static class Program
    {

        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var model = new GameModel();
            var view = new Form1(model);
            var controller = new GameController(model);
            view.KeyDown += controller.OnKeyDown;
            view.KeyUp += controller.OnKeyUp;
            view.StartRequested += controller.OnRestartRequested;
            view.RestartRequested += controller.OnRestartRequested;
            view.ResumeRequested += controller.OnResumeRequested;
            view.ExitRequested += (sender, e) => view.Close();
            Application.Run(view);
        }
    }
}