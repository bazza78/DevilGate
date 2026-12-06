using Godot;

namespace DevilGate.Scripts.World;

/// <summary>Small Town Square props set along opposite sides of the existing path.</summary>
public partial class MarketLandmark : Node2D
{
    public const string StallId = "market_stall";
    public const string HatchId = "market_hatch";
    public bool IsStall { get; init; }

    public static Vector2 Stall => SafehouseLayout.Iso(5.5f, 5.7f);
    public static Vector2 Hatch => SafehouseLayout.Iso(8.2f, 8.55f);
    public static Vector2 StallApproach => SafehouseLayout.Iso(5.5f, 7f);
    public static Vector2 HatchApproach => SafehouseLayout.Iso(8.2f, 7f);
    public static Vector2 StallFocus => Stall + new Vector2(0, -35);
    public static Vector2 HatchFocus => Hatch + new Vector2(0, -20);

    public Vector2[] Footprint
    {
        get
        {
            var halfWidth = IsStall ? 32 : 24;
            var halfDepth = IsStall ? 12 : 9;
            return new[]
            {
                Position + new Vector2(-halfWidth, -halfDepth),
                Position + new Vector2(0, -2 * halfDepth),
                Position + new Vector2(halfWidth, -halfDepth),
                Position
            };
        }
    }

    public override void _Ready()
    {
        // The town root sorts the player and props by their ground anchors.
        // Keep the prop on the player's Z layer so a visitor in front stays visible.
        var sign = new Label
        {
            Position = new Vector2(-50, IsStall ? -85 : -59),
            Size = new Vector2(100, 20),
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            ZIndex = 2,
            Text = IsStall ? "Filter stall" : "Service hatch",
            Modulate = new Color("edd5ac")
        };
        sign.AddThemeColorOverride("font_outline_color", new Color("101c25"));
        sign.AddThemeConstantOverride("outline_size", 5);
        AddChild(sign);
    }

    public override void _Draw()
    {
        if (IsStall)
        {
            IsoDraw.Box(this, new Vector2(0, -12), 32, 12, 24, new Color("ba9b73"), new Color("654b43"), new Color("46393a"));
            for (int x = -26; x <= 26; x += 52)
                DrawLine(new Vector2(x, -20), new Vector2(x, -62), new Color("b49270"), 3, true);
            for (int x = -18; x <= 18; x += 12)
            {
                DrawRect(new Rect2(x - 4, -37, 8, 12), new Color("b4cabb"));
                DrawLine(new Vector2(x - 3, -33), new Vector2(x + 3, -33), new Color("506e6c"), 2);
            }
            DrawPolygon(new[] { new Vector2(-34, -55), new Vector2(-21, -70), new Vector2(30, -70), new Vector2(36, -55) },
                new[] { new Color("b67148") });
            DrawLine(new Vector2(-34, -55), new Vector2(36, -55), new Color("e0a36b"), 4, true);
        }
        else
        {
            IsoDraw.Box(this, new Vector2(0, -9), 24, 9, 30, new Color("8da7a7"), new Color("415c64"), new Color("2d424e"));
            DrawRect(new Rect2(-13, -28, 22, 18), new Color("182f3b"));
            DrawLine(new Vector2(-10, -20), new Vector2(5, -20), new Color("648b87"), 2);
            DrawCircle(new Vector2(15, -21), 3, new Color("e0ae71"));
        }
    }
}
