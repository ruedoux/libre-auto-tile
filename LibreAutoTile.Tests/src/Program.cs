// For [ModuleInitializer] in test class registration
global using System.Runtime.CompilerServices;
using SimpleTest;

namespace LibreAutoTile.Tests;

public static class Program
{
  public static void Main(string[] args)
  {
    if (!new SimpleTestPrinter(Console.WriteLine).Run(args))
      Environment.Exit(1);
  }
}