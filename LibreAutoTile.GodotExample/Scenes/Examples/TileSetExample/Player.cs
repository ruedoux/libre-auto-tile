using Godot;

namespace LibreAutoTile.GodotExample.Scenes;

public partial class Player : CharacterBody2D
{
  public float Speed = 600.0f;

  public override void _PhysicsProcess(double delta)
  {
    Velocity = GetMovementInput() * Speed;
    MoveAndSlide();
  }

  private static Vector2 GetMovementInput()
  {
    Vector2 input = Vector2.Zero;

    if (Input.IsPhysicalKeyPressed(Key.W) || Input.IsPhysicalKeyPressed(Key.Up))
      input.Y -= 1;
    if (Input.IsPhysicalKeyPressed(Key.S) || Input.IsPhysicalKeyPressed(Key.Down))
      input.Y += 1;
    if (Input.IsPhysicalKeyPressed(Key.A) || Input.IsPhysicalKeyPressed(Key.Left))
      input.X -= 1;
    if (Input.IsPhysicalKeyPressed(Key.D) || Input.IsPhysicalKeyPressed(Key.Right))
      input.X += 1;

    return input.Normalized();
  }
}
