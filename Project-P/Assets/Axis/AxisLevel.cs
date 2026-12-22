using UnityEngine;
using System;
using System.Collections.Generic;

public class AxisLevel : MonoBehaviour
{
    public enum Way { Up, Right, Down, Left }
    [Serializable] public class Trap {
        public float distance=8, length=1, depth=2;
        public bool opposite;
    }
    [Serializable] public class Section {
        public Way direction;
        public float length=24, width=8;
        public bool stageEnd;
        public List<Trap> traps=new List<Trap>();
        public Vector2 Forward => direction switch {
            Way.Up=>Vector2.up, Way.Down=>Vector2.down,
            Way.Left=>Vector2.left, _=>Vector2.right };
        public bool Vertical => Forward.x==0;
        public Vector2 Across => Vertical ? Vector2.right : Vector2.up;
    }
    public Sprite square;
    public List<Section> sections=new List<Section>();
    [HideInInspector] public GameObject generated;
    [HideInInspector] public List<Vector2> origins=new List<Vector2>();
    public Vector2 StartPoint(int i) {
        var s=sections[i];
        return origins[i]+s.Forward*.55f-s.Across*(s.width*.5f-.52f);
    }
    void Reset(){
        foreach(Way d in Enum.GetValues(typeof(Way))){
            var s=new Section{direction=d,stageEnd=d==Way.Left};
            s.traps.Add(new Trap{depth=s.Vertical?2.5f:1.3f});
            s.traps.Add(new Trap{distance=17,opposite=true,depth=s.Vertical?2.5f:3});
            sections.Add(s);
        }
    }
    Sprite tile;

    void Awake(){
        if(sections.Count==0)return;
        tile=square ? square : Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),Vector2.one*.5f,Texture2D.whiteTexture.width,0,SpriteMeshType.FullRect);
        if(generated){
            generated.SetActive(false);
            Destroy(generated);
        }
        BuildGeometry(tile);
        if(FindFirstObjectByType<AxisRunner>())return;
        var cam=Camera.main;
        if(!cam){
            cam=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
            cam.tag="MainCamera";
        }
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.025f,.045f,.095f);
        var player=new GameObject("Runner");
        var runner=player.AddComponent<AxisRunner>();
        runner.level=this;
        runner.view=cam;
        var body=player.GetComponent<Rigidbody2D>();
        body.freezeRotation=true;
        body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
        body.gravityScale=0;
        var skin=new GameObject("Core").AddComponent<SpriteRenderer>();
        skin.transform.SetParent(player.transform,false);
        skin.sprite=tile;
        skin.transform.localScale=new Vector3(1/tile.bounds.size.x,1/tile.bounds.size.y,1);
        skin.sortingOrder=5;
        skin.color=new Color(1,.84f,.22f);
        var visor=new GameObject("Visor").AddComponent<SpriteRenderer>();
        visor.transform.SetParent(skin.transform,false);
        visor.sprite=tile;
        visor.sortingOrder=6;
        visor.color=cam.backgroundColor;
        visor.transform.localScale=new Vector3(.65f,.23f,1);
        visor.transform.localPosition=new Vector3(.18f*tile.bounds.size.x,.09f*tile.bounds.size.y,0);
    }

    void OnDestroy(){
        if(tile && tile!=square)Destroy(tile);
    }

    public void BuildGeometry(Sprite sprite){
        var l=this;
        var root=new GameObject("AXIS Generated");
        root.transform.SetParent(l.transform,false);
        l.generated=root;l.origins.Clear();
        float x=0;
        for(int i=0;i<l.sections.Count;i++){
            var s=l.sections[i];
            var parent=new GameObject($"{i+1:00} {s.direction}").transform;
            parent.SetParent(root.transform,false);
            Vector2 origin=(Vector2)l.transform.position+Vector2.right*(x+(s.Vertical?s.width/2:s.direction==AxisLevel.Way.Left?s.length:0));
            l.origins.Add(origin);
            x+=(s.Vertical?s.width:s.length)+30;
            void Block(string name,float along,float across,float length,float depth,bool trap=false,bool marker=false){
                var go=new GameObject(name);
                go.transform.SetParent(parent,false);
                go.transform.position=origin+s.Forward*along+s.Across*across;
                var size=s.Vertical?new Vector2(depth,length):new Vector2(length,depth);
                var r=go.AddComponent<SpriteRenderer>();
                r.sprite=sprite;
                go.transform.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);
                r.color=trap?new Color(1,.12f,.23f):marker?Color.cyan:new Color(.09f,.17f,.28f);
                r.sortingOrder=marker?1:-1;
                if(marker)return;
                var box=go.AddComponent<BoxCollider2D>();
                box.size=sprite.bounds.size;
                if(trap){box.isTrigger=true;go.AddComponent<AxisHazard>();}
                
            }
            foreach(int sign in new[]{-1,1})Block("Wall",s.length/2,sign*(s.width+1)/2,s.length+2,1);
            foreach(int side in new[]{-1,1}){
                float edge=side*(s.width/2+.04f);
                Block("Rail",s.length/2,edge,s.length,.08f,false,true);
                for(float a=1;a<s.length;a+=2)
                    Block("Tick",a,edge+side*.28f,.08f,.32f,false,true);
            }
            Block("Start",-.5f,0,1,s.width);
            Block("Exit",s.length,0,.1f,s.width,false,true);
            foreach(var t in s.traps)Block("Trap",t.distance,(t.opposite?1:-1)*(s.width-t.depth)/2,t.length,t.depth,true);
        }
        }
}

