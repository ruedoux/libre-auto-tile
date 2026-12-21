// For [ModuleInitializer] in test class registration
global using System.Runtime.CompilerServices;
using Godot;
using SimpleTest;

namespace LibreAutoTile.GodotBindings.Tests;

public partial class Run : Node2D
{
  private Task task = null!;

  public override void _Ready()
  {
    GodotAccess.Bind(GetTree());
    var args = OS.GetCmdlineArgs()
      .Where(arg => arg.Contains("--test-class") || arg.Contains("--test-method"))
      .ToArray();

    task = Task.Run(() =>
    {
      if (!new SimpleTestPrinter(Console.WriteLine).Run(args))
        System.Environment.Exit(1);
    });
  }

  public override void _PhysicsProcess(double delta)
  {
    if (task.IsCompleted)
    {
      GodotAccess.Cleanup();
      GetTree().Quit();
    }
  }
}
