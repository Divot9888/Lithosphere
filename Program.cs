using Raylib_cs;
using System.Numerics;

// Initialization
Raylib.InitWindow(800, 600, "Lithosphere");
Raylib.SetTargetFPS(60);
Raylib.DisableCursor();

// Player controller
Camera3D camera = new()
{
    Position = new Vector3(0.0F, 10.0F, 10.0F),
    Target = new Vector3(0.0F, 0.0F, 0.0F),
    Up = new Vector3(0.0F, 1.0F, 0.0F),
    FovY = 45.0F,
    Projection = CameraProjection.Perspective
};

// Planet
Vector3 PlanetPosition = new(0.0F, 0.0F, 0.0F);


while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);

    Update();

    Raylib.EndDrawing();
}

void Update()
{
    Raylib.UpdateCamera(ref camera, CameraMode.Orbital);
    Draw();
}

void Draw()
{
    Raylib.BeginDrawing();
    Raylib.BeginMode3D(camera);

    Raylib.DrawSphere(PlanetPosition, 3.0F, Color.RayWhite);
    Raylib.EndMode3D();
    Raylib.EndDrawing();
}
