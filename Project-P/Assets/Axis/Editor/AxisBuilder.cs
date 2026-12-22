using UnityEngine;
using UnityEditor;
using System.Linq;

[CustomEditor(typeof(AxisLevel))]
public class AxisBuilder : Editor
{
    [MenuItem("Tools/AXIS/Create Level")]
    static void Create(){
        var root=new GameObject("Axis Level");
        Undo.RegisterCreatedObjectUndo(root,"Create Axis Level");
        root.AddComponent<AxisLevel>();
        Selection.activeGameObject=root;
    }
    public override void OnInspectorGUI(){
        DrawDefaultInspector();
        using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode || EditorUtility.IsPersistent(target))){
            if(GUILayout.Button("Build / Rebuild Level")) Build((AxisLevel)target);
        }
    }
    static void Build(AxisLevel l){
        void Error(string msg)=>EditorUtility.DisplayDialog("AXIS",msg,"OK");
        if(l.transform.parent || l.transform.rotation!=Quaternion.identity || l.transform.localScale!=Vector3.one || l.transform.position.z!=0){
            Error("루트에 배치하고 Rotation 0, Scale 1, Z 0으로 설정하세요.");return;
        }
        if(l.sections.Count==0){Error("구간을 추가하세요.");return;}
        for(int i=0;i<l.sections.Count;i++){
            var s=l.sections[i];
            if(s.length<5 || s.width<3 || s.traps.Any(t=>t.length<.5f || t.depth<=0 || t.depth>s.width-1.1f ||
                t.distance-t.length/2<1.5f || t.distance+t.length/2>s.length-.5f)){
                Error($"Sections {i} 의 길이, 폭 또는 함정 범위를 확인하세요.");return;
            }
        }
        var sprite=l.square ? l.square : AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        if(!sprite){Error("Square에 중앙 피벗의 사각형 Sprite를 지정하세요.");return;}
        Undo.IncrementCurrentGroup();
        int group=Undo.GetCurrentGroup();
        Undo.RegisterCompleteObjectUndo(l,"Build Axis");
        if(l.generated && l.generated.transform.parent==l.transform && l.generated.name=="AXIS Generated")
            Undo.DestroyObjectImmediate(l.generated);
        l.BuildGeometry(sprite);
        Undo.RegisterCreatedObjectUndo(l.generated,"Build Axis");
        EditorUtility.SetDirty(l);
        Undo.CollapseUndoOperations(group);
        SceneView.lastActiveSceneView?.FrameSelected();
    }
}


