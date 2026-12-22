using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D),typeof(BoxCollider2D))]
public partial class AxisRunner : MonoBehaviour
{
    public AxisLevel level;
    public Camera view;
    public float runSpeed=10, acceleration=58, jumpSpeed=16, wallSpeed=10;
    public float slideSpeed=2, fallLimit=19, zoom=3;
    Rigidbody2D body;
    int i,stageStart,stage=1,jumps;
    float steer,buffer,previous,boost;
    bool dead,clear;
    AxisLevel.Section S=>level.sections[i];
    void Start(){
        body=GetComponent<Rigidbody2D>();
        if(!level || !view || !level.generated || level.origins.Count!=level.sections.Count || level.sections.Count==0){
            Debug.LogError("AXIS: Level, View 및 Build 상태를 확인하세요.");enabled=false;return;
        }
        body.gravityScale=0;
        body.freezeRotation=true;
        Enter(0);
    }
    void Enter(int index){
        i=index;dead=clear=false;buffer=previous=boost=0;jumps=0;
        body.simulated=true;body.position=S.direction==AxisLevel.Way.Down ? level.origins[i]+Vector2.down*.55f : level.StartPoint(i);
        trailCount=0;
        turn=1;
        sliding=false;
        if(transform.childCount>0)transform.GetChild(0).localRotation=Quaternion.Euler(0,0,Vector2.SignedAngle(Vector2.right,S.Forward));
        body.linearVelocity=Vector2.zero;
        view.orthographic=true;
    }
    void Update(){
#if ENABLE_INPUT_SYSTEM
        var k=Keyboard.current;
        if(k==null)return;
        steer=(k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0);
        bool jump=k.spaceKey.wasPressedThisFrame, retry=k.rKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        steer=Input.GetAxisRaw("Horizontal");
        bool jump=Input.GetKeyDown(KeyCode.Space),retry=Input.GetKeyDown(KeyCode.R);
#else
        return;
#endif
#if ENABLE_INPUT_SYSTEM || ENABLE_LEGACY_INPUT_MANAGER
        if(retry){waiting=false;Enter(stageStart);return;}
        if(!jump)return;
        if(waiting){waiting=false;return;}
        if(clear){
            if(i+1==level.sections.Count){stage=1;stageStart=0;}
            else{stage++;stageStart=i+1;}
            Enter(stageStart);
        }else if(!dead)buffer=.12f;
#endif
    }
    void FixedUpdate(){
        if(dead||clear||waiting)return;
        for(int n=trail.Length-1;n>0;n--)trail[n]=trail[n-1];
        trail[0]=body.position;
        trailCount=Mathf.Min(trailCount+1,trail.Length);
        var s=S;
        Vector2 p=body.position-level.origins[i], v=body.linearVelocity;
        float d=Vector2.Dot(p,s.Forward);
        if(d>=s.length){
            if(s.stageEnd||i+1==level.sections.Count){clear=true;body.simulated=false;}
            else Enter(i+1);
            return;
        }
        float edge=s.width/2-.56f;
        bool floor=(s.direction==AxisLevel.Way.Up?d<.56f:!s.Vertical&&p.y<=-edge)&&v.y<=.01f;
        int wall=s.Vertical&&Mathf.Abs(p.x)>=edge&&p.x*v.x>=0?(int)Mathf.Sign(p.x):0;
        sliding=wall!=0 && !floor && v.y<=0;
        if(floor||wall!=0)jumps=0;
        v.y=Mathf.Max(-fallLimit,v.y-32*Time.fixedDeltaTime);
        if(s.Vertical){
            if(wall!=0){
                v.x=steer*wall<0?steer*wallSpeed:0;
                v.y=Mathf.Max(v.y,-slideSpeed);
            }else if(steer!=0 || s.direction==AxisLevel.Way.Down)
                v.x=Mathf.MoveTowards(v.x,steer*wallSpeed,acceleration*Time.fixedDeltaTime);
            v.y=Mathf.Max(v.y,-fallLimit);
        }else v.x=Mathf.MoveTowards(v.x,runSpeed*(s.Forward.x+steer*.3f),acceleration*Time.fixedDeltaTime);
        if(buffer>0&&jumps<2){
            if(wall!=0)v.x=-wall*wallSpeed;
            v.y=s.direction==AxisLevel.Way.Down?10:jumpSpeed;jumps++;buffer=0;
        }
        buffer-=Time.fixedDeltaTime;
        body.linearVelocity=v;
    }
    void OnTriggerEnter2D(Collider2D hit){
        if(!clear && hit.GetComponent<AxisHazard>()){dead=true;body.simulated=false;}
    }
    void LateUpdate(){
        float speed=body.linearVelocity.magnitude;
        boost=Mathf.Clamp01(boost+Mathf.Max(0,speed-previous)/14-Time.deltaTime*2);
        previous=speed;
        float size=Mathf.Max(6,S.width*.55f/Mathf.Min(1,view.aspect))+zoom*(Mathf.Clamp01(speed/24)+boost*.5f);
        view.orthographicSize=Mathf.Lerp(view.orthographicSize,size,1-Mathf.Exp(-9*Time.deltaTime));
        turn=Mathf.Max(0,turn-Time.deltaTime*1.8f);
        intensity=Mathf.Clamp01(speed/20+boost*.4f);
        Vector2 focus=body.position+S.Forward*(2+intensity*2);
        if(S.Vertical)focus.x=level.origins[i].x;
        else focus.y=level.origins[i].y;
        view.transform.position=new Vector3(focus.x,focus.y,-10);
    }
    void OnGUI(){
        if(!enabled||Event.current.type!=EventType.Repaint)return;
        float total=0,done=0;
        for(int j=stageStart;j<level.sections.Count;j++){
            var s=level.sections[j];total+=s.length;
            if(j<i)done+=s.length;
            if(j==i)done+=Mathf.Clamp(Vector2.Dot(body.position-level.origins[i],s.Forward),0,s.length);
            if(s.stageEnd)break;
        }
        Display(done,total);
    }
}

