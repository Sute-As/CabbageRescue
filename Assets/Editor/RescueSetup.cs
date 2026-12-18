using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

/// <summary>Creates persistent Unity assets and the playable scene once, using Unity's own serialization.</summary>
[InitializeOnLoad]
public static class RescueSetup
{
    private const string ScenePath = "Assets/Scenes/Rescue.unity";
    private const string PrefabPath = "Assets/Prefabs/Chest.prefab";
    static RescueSetup() { EditorApplication.delayCall += AutoSetup; }
    private static void AutoSetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || Application.isBatchMode || File.Exists(ScenePath)) return;
        try { Build(); }
        catch (System.Exception exception) { Debug.LogError("Cabbage Rescue setup failed. Use Tools > Cabbage Rescue > Create project. " + exception); }
    }

    [MenuItem("Tools/Cabbage Rescue/Create project")]
    public static void Build()
    {
        if (File.Exists(ScenePath))
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
            return;
        }
        foreach (string folder in new[] {"Scenes", "Prefabs", "Materials", "Animations", "Data"})
            if (!AssetDatabase.IsValidFolder("Assets/" + folder)) AssetDatabase.CreateFolder("Assets", folder);
        Material white = Mat("White", new Color32(240,240,240,255));
        Material ground = Mat("Ground", new Color32(140,140,140,255));
        ItemData cabbage = Item("Cabbage", "Капуста", ItemKind.Cabbage, 1);
        ItemData repair = Item("Repair", "Ремонтные материалы", ItemKind.Repair, 1);
        AnimatorController animator = CreateAnimator();
        Sprite portrait = LoadPortrait();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject chestObject = new GameObject("Chest");
        Chest chest = chestObject.AddComponent<Chest>();
        BoxCollider trigger = chestObject.AddComponent<BoxCollider>(); trigger.isTrigger = true; trigger.center = new Vector3(0,.6f,0); trigger.size = new Vector3(3.0f,2.4f,3.0f);
        Piece("Body", PrimitiveType.Cube, chestObject.transform, new Vector3(0,.42f,0), new Vector3(1.1f,.75f,.85f), white, true);
        GameObject pivot = new GameObject("Lid");
        pivot.transform.SetParent(chestObject.transform,false);
        pivot.transform.localPosition = new Vector3(0,.82f,.42f);
        Piece("Lid", PrimitiveType.Cube, pivot.transform, new Vector3(0,.08f,-.42f), new Vector3(1.17f,.18f,.91f), white);
        GameObject marker = Piece("Item", PrimitiveType.Sphere, chestObject.transform,
            new Vector3(0,1.3f,0), Vector3.one*.2f,white);
        Animator a = chestObject.AddComponent<Animator>(); a.runtimeAnimatorController = animator;
        Set(chest, "lidAnimator", a); Set(chest, "availableMarker", marker);
        PrefabUtility.SaveAsPrefabAsset(chestObject, PrefabPath);
        Object.DestroyImmediate(chestObject);
        Chest prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath).GetComponent<Chest>();

        Piece("Ground",PrimitiveType.Cube,null,new Vector3(0,-.25f,0),new Vector3(30,.5f,30),ground,true);
        GameObject environment = new GameObject("Walls");
        foreach (int side in new[] {-1,1})
        {
            Piece("Wall",PrimitiveType.Cube,environment.transform,new Vector3(0,.5f,side*14.5f),new Vector3(29,1,.22f),white,true);
            Piece("Wall",PrimitiveType.Cube,environment.transform,new Vector3(side*14.5f,.5f,0),new Vector3(.22f,1,29),white,true);
        }
        GameObject cartObject = new GameObject("Cart");
        Cart cart = cartObject.AddComponent<Cart>();
        BoxCollider cartTrigger = cartObject.AddComponent<BoxCollider>();
        cartTrigger.isTrigger = true; cartTrigger.center = new Vector3(0,.65f,0); cartTrigger.size = new Vector3(4.0f,2.5f,3.7f);
        Piece("Cart base",PrimitiveType.Cube,cartObject.transform,new Vector3(0,.7f,0),new Vector3(2.2f,.65f,1.4f),white,true);
        foreach (float side in new[] {-1f,1f})
        {
            GameObject wheel = Piece("Wheel",PrimitiveType.Cylinder,cartObject.transform,new Vector3(0,.45f,side*.8f),new Vector3(.85f,.12f,.85f),white);
            wheel.transform.localRotation = Quaternion.Euler(90,0,0);
        }

        GameObject sessionObject = new GameObject("Game Session");
        GameSession game = sessionObject.AddComponent<GameSession>();
        GameHud hud = sessionObject.AddComponent<GameHud>();
        Set(hud,"game",game); Set(hud,"merchantPortrait",portrait);
        GameObject playerObject = new GameObject("Player"); playerObject.transform.position = new Vector3(0,.9f,-3.15f);
        CapsuleCollider playerCollider = playerObject.AddComponent<CapsuleCollider>(); playerCollider.height = 1.8f; playerCollider.radius = .34f;
        Rigidbody rb = playerObject.AddComponent<Rigidbody>(); rb.useGravity = false; rb.interpolation = RigidbodyInterpolation.Interpolate; rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        playerObject.AddComponent<Inventory>();
        PlayerMotor player = playerObject.AddComponent<PlayerMotor>(); Set(player,"game",game);
        Piece("Player capsule",PrimitiveType.Capsule,playerObject.transform,Vector3.zero,new Vector3(.65f,.9f,.65f),white);

        GameObject spawnObject = new GameObject("Chest Spawner");
        ChestSpawner spawner = spawnObject.AddComponent<ChestSpawner>();
        Set(spawner,"chestPrefab",prefab); Set(spawner,"cabbage",cabbage); Set(spawner,"repair",repair);
        GameObject points = new GameObject("Spawn points");
        var locations = new System.Collections.Generic.List<Transform>();
        for (int x=-2; x<=2; x++)
            for (int z=-2; z<=2; z++)
            {
                if (x==0 && z==0) continue;
                GameObject p = new GameObject("Point " + x + " " + z);
                p.transform.SetParent(points.transform,false);
                p.transform.position = new Vector3(x*5.1f,0,z*5.1f);
                p.transform.rotation = Quaternion.Euler(0, (x+z)*25, 0);
                locations.Add(p.transform);
            }
        SerializedObject s = new SerializedObject(spawner);
        SerializedProperty array = s.FindProperty("spawnPoints"); array.arraySize = locations.Count;
        for (int i=0;i<locations.Count;i++) array.GetArrayElementAtIndex(i).objectReferenceValue = locations[i];
        s.ApplyModifiedPropertiesWithoutUndo();
        Set(game,"cart",cart); Set(game,"spawner",spawner); Set(game,"player",player); Set(game,"hud",hud);

        GameObject cameraObject = new GameObject("Main Camera"); cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>(); camera.fieldOfView = 58;
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color32(178,178,178,255);
        cameraObject.AddComponent<AudioListener>();
        cameraObject.transform.position = playerObject.transform.position + new Vector3(0,10,-9);
        cameraObject.transform.LookAt(playerObject.transform.position+Vector3.up*.4f);
        FollowCamera follow = cameraObject.AddComponent<FollowCamera>(); Set(follow,"target",playerObject.transform);

        GameObject sun = new GameObject("Sun"); Light light = sun.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.2f; light.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(48,-32,0);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.55f,.55f,.55f);
        PlayerSettings.productName = "Cabbage Rescue";
        PlayerSettings.companyName = "Stepan Potapenko";
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("Unable to save scene.");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath,true) };
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Selection.activeGameObject = sessionObject;
        Debug.Log("Cabbage Rescue: scene created. Press Play.");
    }
    private static void Set(Object target, string field, Object value)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty property = so.FindProperty(field);
        if (property == null) throw new System.InvalidOperationException("Missing serialized field: " + field);
        property.objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo();
    }
    private static Material Mat(string name, Color color)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null) return mat;
        mat = new Material(Shader.Find("Standard")) { color = color };
        AssetDatabase.CreateAsset(mat,path); return mat;
    }
    private static ItemData Item(string name,string label,ItemKind kind,int amount)
    {
        string path = "Assets/Data/" + name + ".asset";
        ItemData data = AssetDatabase.LoadAssetAtPath<ItemData>(path);
        if (data != null) return data;
        data = ScriptableObject.CreateInstance<ItemData>(); data.Configure(label,kind,amount); AssetDatabase.CreateAsset(data,path); return data;
    }
    private static Sprite LoadPortrait()
    {
        string path = "Assets/Art/Merchant.png";
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return null;
        if (importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    private static GameObject Piece(string name,PrimitiveType type,Transform parent,Vector3 position,Vector3 scale,Material material,bool solid=false)
    {
        GameObject o = GameObject.CreatePrimitive(type); o.name = name;
        if (parent != null) o.transform.SetParent(parent,false);
        o.transform.localPosition = position; o.transform.localScale = scale;
        o.GetComponent<Renderer>().sharedMaterial = material;
        if (!solid) Object.DestroyImmediate(o.GetComponent<Collider>());
        return o;
    }
    private static AnimatorController CreateAnimator()
    {
        string path = "Assets/Animations/Chest.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller != null) return controller;
        AnimationClip closed = Pose("Closed",0);
        AnimationClip open = Pose("Open",105);
        controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        controller.AddParameter("Open",AnimatorControllerParameterType.Bool);
        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState c = machine.AddState("Closed",new Vector3(230,40)); c.motion = closed;
        AnimatorState o = machine.AddState("Open",new Vector3(480,40)); o.motion = open;
        machine.defaultState = c;
        AnimatorStateTransition opening = c.AddTransition(o);
        opening.hasExitTime=false; opening.hasFixedDuration=true; opening.duration=.32f; opening.AddCondition(AnimatorConditionMode.If,0,"Open");
        AnimatorStateTransition closing = o.AddTransition(c);
        closing.hasExitTime=false; closing.hasFixedDuration=true; closing.duration=.32f; closing.AddCondition(AnimatorConditionMode.IfNot,0,"Open");
        return controller;
    }
    private static AnimationClip Pose(string name,float angle)
    {
        string path = "Assets/Animations/" + name + ".anim";
        AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (existing != null) return existing;
        AnimationClip clip = new AnimationClip { name = name, frameRate=30 };
        Quaternion q = Quaternion.Euler(angle,0,0);
        float[] values = {q.x,q.y,q.z,q.w};
        string[] fields = {"m_LocalRotation.x","m_LocalRotation.y","m_LocalRotation.z","m_LocalRotation.w"};
        for (int i=0;i<4;i++)
            AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve("Lid",typeof(Transform),fields[i]),AnimationCurve.Constant(0,1,values[i]));
        clip.EnsureQuaternionContinuity(); AssetDatabase.CreateAsset(clip,path); return clip;
    }
}
