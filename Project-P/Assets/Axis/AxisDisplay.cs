using UnityEngine;

public partial class AxisRunner
{
    bool waiting=true, sliding;
    float turn, intensity;
    readonly Vector2[] trail=new Vector2[12];
    int trailCount;
    GUIStyle label;
    static readonly Color Mint=new Color(.22f,1,.88f);
    static readonly Color Ink=new Color(.025f,.05f,.11f,.94f);

    static void Panel(Rect rect,Color color){
        GUI.color=color;
        GUI.DrawTexture(rect,Texture2D.whiteTexture);
        GUI.color=Color.white;
    }

    void Caption(Rect rect,string message,int size,Color color,TextAnchor align=TextAnchor.MiddleCenter){
        label.fontSize=size;
        label.alignment=align;
        label.normal.textColor=color;
        GUI.Label(rect,message,label);
    }

    void Display(float done,float total){
        label??=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold};
        float w=Screen.width,h=Screen.height;
        float scale=Mathf.Min(w/800,h/450);
        var original=GUI.matrix;
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        w/=scale; h/=scale;
        float cx=w/2,cy=h/2;
        bool paused=waiting||dead||clear;
        if(!paused){
            float unit=h/(2*view.orthographicSize);
            for(int n=trailCount-1;n>=1;n-=2){
                Vector3 pos=view.WorldToScreenPoint(trail[n])/scale;
                float fade=1f-(float)n/trail.Length;
                float size=unit*(.36f+.54f*fade);
                Panel(new Rect(pos.x-size/2,h-pos.y-size/2,size,size),new Color(1,.69f,.12f,.42f*fade*intensity));
            }
            for(int n=0;n<54;n++){
                float lane=Mathf.Repeat(n*.618034f,1)*.21f;
                if(n%2==0)lane=1-lane;
                float t=Mathf.Repeat(n*.371f+Time.time*(.64f+n%5*.14f),1);
                float length=(15+n%8*8)*intensity;
                if(S.Forward.x+S.Forward.y<0)t=1-t;
                var line=S.Vertical ? new Rect(w*lane,h*t,1,length) : new Rect(w*(1-t),h*lane,length,1);
                Panel(line,new Color(.36f,.86f,1,.36f*intensity));
            }
            Panel(new Rect(0,0,w,h),new Color(.25f,.95f,1,turn*turn*.18f));
        }
        Panel(new Rect(0,0,w,48),Ink);
        Caption(new Rect(20,0,190,44),$"AXIS   /   {stage:00}     {S.direction.ToString().ToUpperInvariant()}",16,Mint,TextAnchor.MiddleLeft);
        Caption(new Rect(cx-125,0,250,44),$"{done:000.0}   /   {total:000} M",17,Color.white);
        Caption(new Rect(w-200,0,180,44),$"{body.linearVelocity.magnitude*3.6f:000} KM/H",17,Color.white,TextAnchor.MiddleRight);
        Panel(new Rect(0,45,w*Mathf.Clamp01(done/total),3),Mint);
        if(paused){
            Panel(new Rect(0,48,w,h-48),new Color(0,0,.03f,.42f));
            Panel(new Rect(cx-230,cy-84,460,168),Ink);
            var accent=dead?new Color(1,.24f,.35f):Mint;
            Panel(new Rect(cx-230,cy-84,460,3),accent);
            bool last=i+1==level.sections.Count;
            Caption(new Rect(cx-230,cy-72,460,64),waiting?"A X I S":dead?"GAME OVER":last?"ALL CLEAR":"STAGE CLEAR",39,accent);
            Caption(new Rect(cx-230,cy-8,460,34),waiting?"A / D   MOVE      SPACE   JUMP x2 / WALL JUMP":$"STAGE  {stage:00}     /     {done:0.0} M",15,Color.white);
            Caption(new Rect(cx-230,cy+32,460,34),waiting?"[ SPACE ]   START":dead?"[ R ]   RETRY STAGE":last?"[ SPACE ]   PLAY AGAIN":"[ SPACE ]   NEXT STAGE",16,accent);
        }else{
            string hint=sliding?"WALL SLIDE    /    SPACE   KICK":S.direction==AxisLevel.Way.Up?"SPACE   WALL JUMP":S.direction==AxisLevel.Way.Down?"A / D   STEER    /    WALL   BRAKE":"A / D   PACE    /    SPACE   JUMP";
            Panel(new Rect(cx-170,h-40,340,32),Ink);
            Caption(new Rect(cx-170,h-40,340,32),hint,13,Mint);
            for(int n=0;n<2;n++)Panel(new Rect(22+n*27,h-28,22,6),jumps>n?Color.gray:Color.yellow);
        }
        GUI.matrix=original;
    }
}

