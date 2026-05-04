
using System.Numerics;
using Raylib_cs;

namespace LorenzSim;

public class Lorenz
{
    public Vector3 state = new(0.1f,0.1f,0.1f);
    public float sigma   = 10f;
    public float rho     = 28;
    public float beta    = 8.0f/3.0f;
    public Vector3 renderColor;
    public List<Vector3> history = [];
    private static readonly Random rand = new((int)new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds());

    public Lorenz()
    {
        renderColor = new(rand.NextSingle(),rand.NextSingle(),rand.NextSingle());
        history.Add(state);
    }

    public void Iterate(float last)
    {
        
        float delta = (float)Raylib.GetTime() - last;
        Vector3 next = new()
        {
            X = state.X + sigma * (state.Y - state.X) * delta,
            Y = state.Y + (state.X * (rho - state.Z) - state.Y) * delta,
            Z = state.Z + (state.X * state.Y - beta * state.Z) * delta
        };
        if (history.Count >= 512)
        {
            history.RemoveAt(0);
        }

        // Since OpenGL(and , by extension, Raylib) uses Y as the "Up" vector, and typically Z is treated as the up vector in Lorenz systems, swap Z and Y to render it "correctly".
        history.Add(new(next.X,next.Z,next.Y));
        state = next;

    }
}