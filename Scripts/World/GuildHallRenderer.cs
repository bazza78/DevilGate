using Godot;
namespace DevilGate.Scripts.World;

/// <summary>Guild architecture and floor decoration; all solid props are separate sorted objects.</summary>
public partial class GuildHallRenderer : Node2D
{
    private static Vector2 P(float i,float j)=>SafehouseLayout.Iso(i,j);
    public override void _Draw()
    {
        DrawRect(new Rect2(-3000,-3000,7000,7000),new Color("14212b"));
        for(int i=0;i<GuildHallLayout.FloorI;i++)for(int j=0;j<GuildHallLayout.FloorJ;j++)
        {
            var corners=SafehouseLayout.TileDiamond(i,j);
            var c=new Color((i+j)%2==0?"59666b":"536167");
            DrawPolygon(corners,new[]{c.Lightened(.035f),c,c.Darkened(.03f),c});
            DrawPolyline(new[]{corners[0],corners[1],corners[2],corners[3],corners[0]},new Color("45575d"),.7f,true);
        }
        // A visible front fascia makes this a substantial room rather than a paper-thin floor.
        FrontEdge(P(0,GuildHallLayout.FloorJ),P(GuildHallLayout.FloorI,GuildHallLayout.FloorJ),new Color("2b414b"));
        FrontEdge(P(GuildHallLayout.FloorI,GuildHallLayout.FloorJ),P(GuildHallLayout.FloorI,0),new Color("20343f"));
        // Reception apron and woven waiting/briefing mats establish separate grounded work areas.
        Inset(8.5f,2.8f,12f,5.6f,new Color("4b5e60"),new Color("81918a"));
        Inset(2.8f,9.2f,6.2f,11.8f,new Color("294a50"),new Color("8a8f71"));
        Inset(11.3f,8.2f,14.6f,10.8f,new Color("2f5053"),new Color("92936f"));
        // Woven teal runner from the entrance through to registration.
        FloorPatch(9.2f,4.6f,10.8f,13.4f,new Color("345454"));
        FloorPatch(10.8f,3.4f,12f,5f,new Color("345454"));
        DrawLine(P(9.4f,5.2f),P(9.4f,13f),new Color("a8956e"),1.5f,true);
        DrawLine(P(10.6f,5.2f),P(10.6f,13f),new Color("a8956e"),1.5f,true);
        Wall(P(0,GuildHallLayout.FloorJ),P(0,0));Wall(P(0,0),P(GuildHallLayout.FloorI,0));
        Banner(P(0,5),P(0,7));Banner(P(13,0),P(14.5f,0));
        foreach(var board in GuildHallLayout.Boards) QuestBoard(board.Anchor);
        // Abstract brass guild compass inlay. Decorative, never a movement blocker.
        var centre=P(9,7);
        DrawSetTransform(centre,0,new Vector2(1,.5f));
        DrawArc(Vector2.Zero,42,0,Mathf.Tau,64,new Color("b9a77c"),2,true);
        DrawPolyline(new[]{new Vector2(0,-33),new Vector2(11,-8),new Vector2(33,0),new Vector2(11,8),new Vector2(0,33),new Vector2(-11,8),new Vector2(-33,0),new Vector2(-11,-8),new Vector2(0,-33)},new Color("d7c397"),2,true);
        DrawSetTransform(Vector2.Zero,0,Vector2.One);
        GroundShadows();
        var door=GuildHallLayout.Entrance;
        DrawColoredPolygon(new[]{door+new Vector2(-17,-8),door+new Vector2(17,8),door+new Vector2(17,-53),door+new Vector2(-17,-69)},new Color("253d48"));
        DrawPolyline(new[]{door+new Vector2(-17,-8),door+new Vector2(-17,-69),door+new Vector2(17,-53),door+new Vector2(17,8)},new Color("bea981"),3,true);
    }
    private void QuestBoard(Vector2 p)
    {
        DrawSetTransform(p+new Vector2(0,3),0,new Vector2(1,.35f));
        DrawCircle(Vector2.Zero,28,new Color(0,0,0,.2f));
        DrawSetTransform(Vector2.Zero,0,Vector2.One);
        var top=p+new Vector2(0,-64);
        DrawLine(p+new Vector2(-15,-2),top+new Vector2(-15,12),new Color("54432e"),4,true);
        DrawLine(p+new Vector2(15,-2),top+new Vector2(15,12),new Color("54432e"),4,true);
        DrawRect(new Rect2(top+new Vector2(-23,-4),new Vector2(46,50)),new Color("22333a"));
        DrawRect(new Rect2(top+new Vector2(-19,0),new Vector2(15,11)),new Color("d8c9a0"));
        DrawRect(new Rect2(top+new Vector2(4,0),new Vector2(15,11)),new Color("cbbd97"));
        DrawRect(new Rect2(top+new Vector2(-19,15),new Vector2(15,20)),new Color("d8c9a0"));
        DrawRect(new Rect2(top+new Vector2(4,15),new Vector2(15,11)),new Color("cbbd97"));
        DrawRect(new Rect2(top+new Vector2(4,30),new Vector2(15,11)),new Color("d8c9a0"));
        DrawCircle(top+new Vector2(-11,-7),2,new Color("7de0cb"));
        DrawCircle(top+new Vector2(11,-7),2,new Color("e8c88e"));
        DrawCircle(top+new Vector2(-11,8),2,new Color("e8c88e"));
        DrawCircle(top+new Vector2(11,8),2,new Color("7de0cb"));
        DrawPolyline(new[]{top+new Vector2(-23,-4),top+new Vector2(23,-4),top+new Vector2(23,46),top+new Vector2(-23,46),top+new Vector2(-23,-4)},new Color("b4a176"),2,true);
    }
    private void FrontEdge(Vector2 a,Vector2 b,Color colour)
    {
        var down=new Vector2(0,12);
        DrawColoredPolygon(new[]{a,b,b+down,a+down},colour);
        DrawLine(a,b,new Color("a2ada0"),1.5f,true);
        DrawLine(a+down,b+down,new Color("162a34"),2,true);
    }
    private void Inset(float i,float j,float x,float y,Color fill,Color trim)
    {
        FloorPatch(i,j,x,y,fill);
        DrawPolyline(new[]{P(i,j),P(x,j),P(x,y),P(i,y),P(i,j)},trim,1,true);
        var seam=new Color(fill.Lightened(.1f),.5f);
        DrawLine(P(i+.13f,j+.13f),P(x-.13f,j+.13f),seam,1,true);
    }
    private void GroundShadows()
    {
        foreach(var prop in GuildHallLayout.Furnishings)
        {
            var points=GuildHallLayout.Contacts[prop.Cell].Feet.Select(p=>GuildHallLayout.ContactOffset(prop,p)).ToArray();
            var min=new Vector2(points.Min(p=>p.X),points.Min(p=>p.Y));
            var max=new Vector2(points.Max(p=>p.X),points.Max(p=>p.Y));
            var centre=(min+max)*.5f+prop.Anchor;
            var radii=(max-min)*.5f+new Vector2(3,2);
            for(int layer=3;layer>=1;layer--)
            {
                DrawSetTransform(centre,0,radii*(1+layer*.09f));
                DrawCircle(Vector2.Zero,1,new Color(0,0,0,.035f));
            }
            foreach(var point in points)
            {
                float radius=Mathf.Max(3,prop.Width*.043f);
                DrawSetTransform(prop.Anchor+point+new Vector2(0,.4f),0,new Vector2(radius,radius*.35f));
                DrawCircle(Vector2.Zero,1,new Color(0,0,0,.22f));
                DrawCircle(Vector2.Zero,.55f,new Color(0,0,0,.13f));
            }
            DrawSetTransform(Vector2.Zero,0,Vector2.One);
        }
    }
    private void FloorPatch(float i,float j,float x,float y,Color colour)=>DrawColoredPolygon(new[]{P(i,j),P(x,j),P(x,y),P(i,y)},colour);
    private void Wall(Vector2 a,Vector2 b)
    {
        var up=new Vector2(0,-100);
        DrawPolygon(new[]{a,b,b+up,a+up},new[]{new Color("728180"),new Color("7b8984"),new Color("c1bba8"),new Color("b4b3a4")});
        DrawLine(a+new Vector2(0,-9),b+new Vector2(0,-9),new Color("40565c"),7,true);
        DrawLine(a+new Vector2(0,-15),b+new Vector2(0,-15),new Color("b4a176"),2,true);
        DrawLine(a+up,b+up,new Color("dfd4ba"),5,true);
        int panels=(int)(a.DistanceTo(b)/62);
        for(int k=1;k<panels;k++)
        {
            var p=a.Lerp(b,k/(float)panels);
            DrawLine(p+new Vector2(0,-18),p+up+new Vector2(0,5),new Color("8c968d"),1,true);
        }
    }
    private void Banner(Vector2 a,Vector2 b)
    {
        a+=new Vector2(0,-84);b+=new Vector2(0,-84);var d=new Vector2(0,56);
        DrawColoredPolygon(new[]{a,b,b+d,(a+b)*.5f+d+new Vector2(0,8),a+d},new Color("244d55"));
        DrawPolyline(new[]{a+d,a,b,b+d},new Color("c6aa73"),2,true);
        var c=(a+b)*.5f+d*.48f;
        DrawPolyline(new[]{c+new Vector2(0,-13),c+new Vector2(9,0),c+new Vector2(0,13),c+new Vector2(-9,0),c+new Vector2(0,-13)},new Color("d9be83"),2,true);
    }
}
