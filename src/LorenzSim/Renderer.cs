
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using Raylib_cs;
using rlImGui_cs;
using ImGuiNET;

namespace LorenzSim;

public class Renderer
{
    private readonly int[] systemLimits = [0, 10];
    private List<Lorenz> systems = [];
    private Camera3D camera;
    private bool renderAxes = true;
    private bool renderGrid = true;
    private bool renderVisuals = true;
    private bool runLorenz = true;
    private float last = (float)Raylib.GetTime();

    public Renderer()
    {
        camera = new()
        {
            Position = new Vector3(10.0f, 10.0f, 10.0f),
            Target = new Vector3(0, 0, 0),
            Up = new Vector3(0.0f, 1.0f, 0.0f),
            FovY = 45.0f,
            Projection = CameraProjection.Perspective
        };
    }

    private void ProcessCamera()
    {
        if (Raylib.IsMouseButtonDown(MouseButton.Right) || Math.Abs(Raylib.GetMouseWheelMove()) > 0)
        {
            Raylib.UpdateCamera(ref camera, CameraMode.ThirdPerson);
        }
        else
        {
            Raylib.UpdateCamera(ref camera, CameraMode.Custom);
        }
    }

    private void ProcessSystems()
    {
        if ((float)Raylib.GetTime() - last > 0.15)
        {
            last = (float)Raylib.GetTime();
        }
        foreach (Lorenz x in systems)
        {
            x.Iterate(last);
        }
        last = (float)Raylib.GetTime();
    }

    private void DrawImGui()
    {
        rlImGui.Begin();
        if (ImGui.Begin("LorenzSim"))
        {
            if (ImGui.TreeNode("Instructions(Read first!)"))
            {
                ImGui.TextWrapped("- Use right mouse and your scroll wheel to orbit and zoom the camera.");
                ImGui.TextWrapped("- To run your systems, ensure the \"Run Lorenz Iterations\" toggle is enabled. Otherwise, your systems may be present, but they won't be updated.");
                ImGui.TextWrapped("- In Lorenz Systems, click \"Add a system\" to create a new system.");
                ImGui.TextWrapped("- To view your system's current state, open the dropdown below the add/remove buttons with the index of your system.");
                ImGui.TextWrapped("- In this menu, you can also change the color from the randomly assigned RGB value to a color of your choosing. You can also view the current Vector3 position value of the system at the given moment, and the equation variables.");
                ImGui.TextWrapped("- By default, this system will use the Prandtl, Rayleigh and geometric ratio from the original Lorenz paper for Sigma, Rho and Beta values. To change this, use the slider with the given variable name.");
                ImGui.TextWrapped("- To remove the last created system, click \"Remove a system\".");
                ImGui.TextWrapped("- To adjust visuals, use the options in the \"Visual Settings\" menu. Here, you can toggle rendering of the grid, front/right/up axes and the transform visuals themselves.");
                ImGui.TreePop();
            }

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();

            ImGui.Checkbox("Run Lorenz Iterations", ref runLorenz);
            if (ImGui.TreeNode("Lorenz Systems"))
            {
                ImGui.Text($"Render a maximum of {systemLimits[1]} systems at once.");
                if (ImGui.Button("Add a system"))
                {
                    if (systems.Count < systemLimits[1])
                    {
                        Lorenz system = new();
                        systems.Add(system);
                    }
                }

                ImGui.SameLine();

                if (ImGui.Button("Remove a system"))
                {
                    if (systems.Count > 0)
                    {
                        systems.RemoveAt(systems.Count - 1);
                    }
                }

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                for (int i = 0; i < systems.Count; i++)
                {
                    Lorenz system = systems[i];
                    if (ImGui.TreeNode($"System {i + 1}"))
                    {
                        ImGui.Text($"<X={system.state.X:+000.000;-000.000;000.000}, Y={system.state.Z:+000.000;-000.000;000.000}, Z={system.state.Y:+000.000;-000.000;000.000}>");
                        ImGui.Separator();

                        if (ImGui.TreeNode("Color"))
                        {
                            ImGui.ColorPicker3("Color Picker", ref system.renderColor);
                            ImGui.TreePop();
                        }
                        ImGui.SliderFloat("Sigma", ref system.sigma, 2.0f, 10.0f);
                        ImGui.SliderFloat("Rho", ref system.rho, 18.0f, 48.0f);
                        ImGui.SliderFloat("Beta", ref system.beta, -10.0f, 10.0f);

                        ImGui.TreePop();
                    }
                }

                ImGui.Spacing();
                ImGui.TreePop();
            }

            if (ImGui.TreeNode("Visual Settings"))
            {
                ImGui.Checkbox("Render Visuals", ref renderVisuals);
                ImGui.Checkbox("Render Axes", ref renderAxes);
                ImGui.Checkbox("Render Grid", ref renderGrid);
                ImGui.TreePop();
            }

            if (ImGui.TreeNode("Statistics"))
            {
                if (ImGui.TreeNode("Render"))
                {
                    int mon = Raylib.GetCurrentMonitor();
                    ImGui.Text($"FPS: {Raylib.GetFPS()}");
                    ImGui.Text($"Monitor ID: {mon}");
                    ImGui.Text($"Refresh Rate(Hz): {Raylib.GetMonitorRefreshRate(mon)}");
                    ImGui.TreePop();
                }

                if (ImGui.TreeNode("Versions"))
                {
                    ImGui.Text($"LorenzSim: {Assembly.GetExecutingAssembly().GetName().Version}");
                    ImGui.Text($"Raylib-cs: {Raylib.RAYLIB_VERSION}");
                    ImGui.Text($"Dotnet: {RuntimeInformation.FrameworkDescription} ({RuntimeInformation.RuntimeIdentifier})");
                    ImGui.TreePop();
                }

                ImGui.TreePop();
            }

            if (ImGui.TreeNode("About"))
            {
                ImGui.TextWrapped("This project was created in 2026 for South Dakota Mines' MATH321 final project assignment.");
                ImGui.Spacing();
                ImGui.TextWrapped("To find the most up-to-date code, go to: ");
                ImGui.SameLine();
                ImGui.TextLinkOpenURL("https://github.com/geschmit/lorenzsim");

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();

                ImGui.TextWrapped("This project is licensed under the Apache-2.0 software license.");

                ImGui.TreePop();
            }

        }
        ImGui.End();
        rlImGui.End();
    }

    private void RenderSystems()
    {
        foreach (Lorenz system in systems)
        {
            Vector3? last = null;
            float len = system.history.Count;
            float idx = 0;

            foreach (Vector3 x in system.history)
            {
                if (last is not null)
                {
                    Raylib.DrawLine3D((Vector3)last, x, new(system.renderColor.X, system.renderColor.Y, system.renderColor.Z, idx / len));
                }
                idx += 1;
                last = x;
            }
        }
    }

    public void RunRenderer()
    {
        Raylib.SetConfigFlags(ConfigFlags.VSyncHint | ConfigFlags.ResizableWindow | ConfigFlags.Msaa4xHint);
        Raylib.InitWindow(1280, 720, "LorenzSim");
        Raylib.SetTargetFPS(120);
        rlImGui.Setup(true);

        while (!Raylib.WindowShouldClose())
        {
            ProcessCamera();

            if (runLorenz)
            {
                ProcessSystems();
            }

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            Raylib.BeginMode3D(camera);
            if (renderAxes)
            {
                Raylib.DrawRay(new(new(0, 0, 0), new(1, 0, 0)), Color.Red);
                Raylib.DrawRay(new(new(0, 0, 0), new(0, 0, 1)), Color.Green);
                Raylib.DrawRay(new(new(0, 0, 0), new(0, 1, 0)), Color.Blue);
            }

            if (renderGrid)
            {
                Raylib.DrawGrid(20, 5);
            }

            if (renderVisuals)
            {
                RenderSystems();
            }


            Raylib.EndMode3D();

            DrawImGui();
            Raylib.EndDrawing();
        }
        rlImGui.Shutdown();
        Raylib.CloseWindow();
    }
}