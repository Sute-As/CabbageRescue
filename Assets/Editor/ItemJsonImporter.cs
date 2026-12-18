using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public sealed class ItemJsonImporter : EditorWindow
{
    [Serializable] private class ItemJson { public string id; public string displayName; public string kind; public int amount; }
    private string status = "Выберите JSON-файл с характеристиками предмета.";
    private MessageType statusType = MessageType.Info;
    [MenuItem("Tools/Cabbage Rescue/Import item JSON")]
    public static void Open() => GetWindow<ItemJsonImporter>("Импорт предметов");
    private void OnGUI()
    {
        EditorGUILayout.LabelField("Импорт предмета", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("{\"id\":\"cabbage\",\"displayName\":\"Капуста\",\"kind\":\"Cabbage\",\"amount\":1}",MessageType.None);
        if (GUILayout.Button("Выбрать JSON",GUILayout.Height(32)))
        {
            string path = EditorUtility.OpenFilePanel("Выберите JSON", "", "json");
            if (!string.IsNullOrEmpty(path)) Import(path);
        }
        EditorGUILayout.HelpBox(status,statusType);
    }
    private void Import(string path)
    {
        try
        {
            if (new FileInfo(path).Length > 1024*1024) throw new FormatException("Файл слишком большой.");
            string json = File.ReadAllText(path);
            ItemJson item = JsonUtility.FromJson<ItemJson>(json);
            if (item == null || string.IsNullOrWhiteSpace(item.id) || !Regex.IsMatch(item.id,@"^[A-Za-z0-9_-]+$") ||
                string.IsNullOrWhiteSpace(item.displayName) || item.amount <= 0 ||
                (item.kind != "Cabbage" && item.kind != "Repair"))
                throw new FormatException("Нужны id (буквы/цифры/_/-), displayName, kind (Cabbage или Repair) и amount > 0.");
            if (!AssetDatabase.IsValidFolder("Assets/Data")) AssetDatabase.CreateFolder("Assets","Data");
            string assetPath = "Assets/Data/" + item.id.ToLowerInvariant() + ".asset";
            // Case-insensitive match also updates the default assets Cabbage.asset and Repair.asset.
            foreach (string existing in AssetDatabase.FindAssets("t:ItemData",new[] {"Assets/Data"}))
            {
                string candidate = AssetDatabase.GUIDToAssetPath(existing);
                if (string.Equals(candidate,assetPath,StringComparison.OrdinalIgnoreCase)) { assetPath = candidate; break; }
            }
            ItemData data = AssetDatabase.LoadAssetAtPath<ItemData>(assetPath);
            bool updated = data != null;
            if (!updated)
            {
                if (File.Exists(assetPath)) throw new IOException("По этому пути уже находится другой ресурс.");
                data = CreateInstance<ItemData>(); AssetDatabase.CreateAsset(data,assetPath);
            }
            Undo.RecordObject(data,"Import item JSON");
            data.Configure(item.displayName,item.kind=="Cabbage"?ItemKind.Cabbage:ItemKind.Repair,item.amount);
            EditorUtility.SetDirty(data); AssetDatabase.SaveAssets();
            Selection.activeObject = data; status = (updated?"Обновлено: ":"Создано: ")+assetPath; statusType = MessageType.Info;
        }
        catch (Exception ex) { status = "Импорт не выполнен: " + ex.Message; statusType = MessageType.Error; }
    }
}
