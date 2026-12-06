using Raylib_cs;
using System.Numerics;

// Initialization
Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
Raylib.InitWindow(800, 600, "Lithosphere");
Raylib.SetTargetFPS(60);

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
    Draw();

    Raylib.EndDrawing();
}

void Update()
{
    Raylib.UpdateCamera(ref camera, CameraMode.Orbital);

    float distance = camera.Position.Length();
    if(distance > 0.0F)
    {
        float clampedDistance = Math.Clamp(distance, 10.0F, 20.0F);
        camera.Position = Vector3.Normalize(camera.Position) * clampedDistance;
    }
}

void Draw()
{
    Raylib.BeginMode3D(camera);

    Raylib.DrawSphere(PlanetPosition, 3.0F, Color.RayWhite);
    Raylib.EndMode3D();
}
