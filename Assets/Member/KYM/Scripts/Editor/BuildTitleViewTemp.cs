using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Member.KYM.Scripts.CoreSystem;
using Object = UnityEngine.Object;

public static class BuildTitleViewTemp
{
    const string K = "Assets/Member/KYM/";
    const string G = K+"01.Graphics/Map_Assets/";
    const string V = G+"Smokey's Voxel Nature Pack/Prefabs/";
    const string M = G+"Voxel_Medieval_Castle_Village_Pack/OBJ/";
    const string OutPath = K+"03.GameModules/MapData/TutorialTitleView.prefab";
    static Transform root;
    static Transform Child(Transform p, string name, Vector3 xyz, float ry = 0, float scale = 1)
    {
        var t=new GameObject(name).transform;
        t.SetParent(p,false);
        t.localPosition=xyz;
        t.localEulerAngles=Vector3.up*ry;
        t.localScale=Vector3.one*scale;
        return t;
    }
    static Transform Model(string path, Transform parent, Vector3 pos, float angle, float scale, string meshName=null)
    {
        var src = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if(!src) throw new Exception(path);
        var f = src.GetComponentsInChildren<MeshFilter>(true).First(x=>meshName==null||x.name==meshName);
        var t = Child(parent,meshName??src.name,pos,angle,scale);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=f.sharedMesh;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=f.GetComponent<MeshRenderer>().sharedMaterials;
        Debug.Log("모델 범위 "+t.name+" "+f.sharedMesh.bounds+" "+f.transform.localEulerAngles);
        return t;
    }
    static void Nature(string name,float x,float y,float z,float angle, float scale)
    {
        Model(V+name+".prefab",root,new(x,y,z),angle,scale);
    }
    static void Windmill(float x,float y,float z,float yaw,float scale)
    {
        var mill=Child(root,"Windmill",new(x,y,z),yaw,scale);
        Model(M+"Windmill.fbx",mill,Vector3.zero,0,1,"windmill");
        var pivot=Child(mill,"Blades",new(0,10,2));
        var obj=new SerializedObject(pivot.gameObject.AddComponent<Rotator>());
        obj.FindProperty("rotate").vector3Value=new(0,0,25);
        obj.ApplyModifiedPropertiesWithoutUndo();
        Model(M+"Windmill.fbx",pivot,new(0,-10,-2),0,1,"windmill_selection");
    }
    public static void Build()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        root=Child(null,"TutorialTitleView",Vector3.zero);
        Nature("Cliff Platforms/Cliff Platform A",0,-5.04f,4,0,10);
        Nature("Cliff Platforms/Cliff Platform B",-9,-8.5f,17,15,14);
        Nature("Cliff Platforms/Cliff Platform A",10,-9.65f,20,0,16);
        Nature("Cliff Platforms/Cliff Platform B",1,-15.5f,37,0,24);
        Windmill(9,-1.65f,20,157,0.94f);
        Windmill(-9,-1.5f,18,213,0.64f);
        Model(M+"castle_gatehouse.obj",root,new(0,-3.5f,36),178,1);
        Nature("Trees/Tree - Large A",-4.2f,-0.1f,4,85,2.5f);
        Nature("Trees/Tree - Large B",5,-0.1f,6,17,2.1f);
        Nature("Trees/Tree - Small A",12,-1.65f,17,60,2.3f);
        Nature("Trees/Tree - Small B",-6,-1.5f,15,20,2.1f);
        Nature("Bushes/Bush A",-2.8f,-0.02f,4.8f,20,2);
        Nature("Bushes/Bush B",3.4f,-0.03f,4.5f,15,2);
        Nature("Rocks/Rock A",2.45f,-0.05f,4.9f,22,2.1f);
        Nature("Rocks/Rock B",-2.9f,-0.03f,5.7f,72,2.7f);
        var rand = new System.Random(19);
        for(int i=0;i<24;i++)
        {
            float x=(i%2==0?1:-1)*(float)(0.55+rand.NextDouble()*3.6);
            float z=(float)(2.6+rand.NextDouble()*5.25);
            Nature("Grass/Grass - Patch "+(i%3==0?"A":"B"),x,-0.02f,z,i*73%360,1.8f+(float)rand.NextDouble()*1.4f);
        }
        var fx=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(K+"03.GameModules/Effects/Particles/VoxelFireflies.prefab"),root);
        fx.transform.localPosition=new(0.8f,0.65f,6);
        root.position=new Vector3(66.5f,9.762f,33.88f)-new Vector3(44.79f,4.94f,6.56f);
        root.rotation=Quaternion.Euler(0,-100.307f,0);
        var saved=PrefabUtility.SaveAsPrefabAsset(root.gameObject,OutPath);
        if(!saved)throw new Exception("저장 실패");
        Debug.Log("배경 저장 완료");
        Preview();
    }
    public static void Preview()
    {
        EditorSceneManager.OpenScene(K+"00.Scenes/Title.unity");
        var level=GameObject.Find("Level").transform;
        Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(OutPath),level);
        var cam=GameObject.Find("Main Camera").GetComponent<Camera>();
        var rt = new RenderTexture(1000,562,24);
        cam.targetTexture=rt;
        cam.Render();
        cam.Render();
        RenderTexture.active=rt;
        var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
        tex.Apply();
        File.WriteAllBytes("Logs/TitleViewPreview.png",tex.EncodeToPNG());
        RenderTexture.active=null;
        cam.targetTexture=null;
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(rt);
    }
}