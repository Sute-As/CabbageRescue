using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class GameHud : MonoBehaviour
{
    [SerializeField] private GameSession game;
    [SerializeField] private Sprite merchantPortrait;
    [SerializeField] private Color ink = Color.white;
    [SerializeField] private Color panel = new Color32(40, 40, 40, 220);
    [SerializeField] private Color accent = new Color32(220, 220, 220, 255);
    private Font font;
    private RectTransform root, menu, gameplay, dialogue, result;
    private Text durability, inventory, progress, prompt, message, record, dialogueText, speaker, nextText, resultTitle, resultDetail;
    private Image healthFill;
    private void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        GameObject canvasObject = new GameObject("Cabbage Rescue UI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = .5f;
        root = canvasObject.GetComponent<RectTransform>();
        if (FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        Build();
    }
    private RectTransform Rect(string objectName, Transform parent, Vector2 min, Vector2 max, Vector2 low, Vector2 high)
    {
        RectTransform r = new GameObject(objectName, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = min; r.anchorMax = max; r.offsetMin = low; r.offsetMax = high;
        return r;
    }
    private RectTransform Block(string name, Transform parent, Vector2 min, Vector2 max, Vector2 low, Vector2 high, Color color)
    {
        RectTransform r = Rect(name, parent, min, max, low, high);
        r.gameObject.AddComponent<Image>().color = color;
        return r;
    }
    private Text Label(string name, Transform parent, Vector2 min, Vector2 max, Vector2 low, Vector2 high,
        string content, int size, TextAnchor align = TextAnchor.MiddleLeft)
    {
        RectTransform r = Rect(name, parent, min, max, low, high);
        Text t = r.gameObject.AddComponent<Text>();
        t.font = font; t.text = content; t.fontSize = size; t.color = ink; t.alignment = align;
        t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Truncate;
        t.raycastTarget = false;
        return t;
    }
    private Text Btn(string name, Transform parent, Vector2 min, Vector2 max, Vector2 low, Vector2 high,
        string content, UnityEngine.Events.UnityAction action)
    {
        RectTransform r = Block(name, parent, min, max, low, high, accent);
        Button b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = r.GetComponent<Image>(); b.onClick.AddListener(action);
        ColorBlock colors = b.colors; colors.highlightedColor = Color.white; colors.pressedColor = Color.gray; b.colors = colors;
        Text t = Label("Label", r, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, content, 22, TextAnchor.MiddleCenter);
        t.color = Color.black; t.fontStyle = FontStyle.Bold;
        return t;
    }
    private void Build()
    {
        Color shade = new Color32(0, 0, 0, 150);
        menu = Block("Menu", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, shade);
        RectTransform m = Block("Menu card", menu, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(-270,-222), new Vector2(270,222), panel);
        Label("Title", m, new Vector2(0,1), new Vector2(1,1), new Vector2(25,-105), new Vector2(-25,-22), "Капустное спасение", 32, TextAnchor.MiddleCenter).fontStyle = FontStyle.Bold;
        Label("Subtitle", m, new Vector2(0,1), new Vector2(1,1), new Vector2(32,-180), new Vector2(-32,-110), "Верни урожай торговцу, пока его тележка не разрушилась.", 22, TextAnchor.MiddleCenter);
        Btn("Start", m, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(-152,-58), new Vector2(152,0), "Начать игру", () => { if (game != null) game.Begin(); });
        Btn("Quit", m, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(-152,-130), new Vector2(152,-72), "Выход", () => { if (game != null) game.Quit(); });
        record = Label("Record", m, new Vector2(0,0), new Vector2(1,0), new Vector2(30,17), new Vector2(-30,60), "", 19, TextAnchor.MiddleCenter);

        gameplay = Rect("Gameplay", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        RectTransform stats = Block("Stats", gameplay, new Vector2(0,1), new Vector2(0,1), new Vector2(20,-204), new Vector2(382,-20), panel);
        durability = Label("Durability", stats, new Vector2(0,1), new Vector2(1,1), new Vector2(18,-45), new Vector2(-18,-12), "", 22);
        RectTransform bar = Block("Health track", stats, new Vector2(0,1), new Vector2(1,1), new Vector2(18,-67), new Vector2(-18,-49), Color.gray);
        healthFill = Block("Health fill", bar, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, accent).GetComponent<Image>();
        inventory = Label("Inventory", stats, new Vector2(0,1), new Vector2(1,1), new Vector2(18,-126), new Vector2(-18,-76), "", 20);
        progress = Label("Progress", stats, new Vector2(0,0), new Vector2(1,0), new Vector2(18,9), new Vector2(-18,50), "", 22);
        Label("Controls", gameplay, new Vector2(1,1), new Vector2(1,1), new Vector2(-365,-70), new Vector2(-20,-20), "WASD / стрелки — движение   E — действие", 19, TextAnchor.MiddleRight);
        RectTransform bottom = Block("Interaction panel", gameplay, new Vector2(.5f,0), new Vector2(.5f,0), new Vector2(-330,20), new Vector2(330,112), panel);
        prompt = Label("Prompt", bottom, new Vector2(0,.5f), Vector2.one, new Vector2(12,0), new Vector2(-12,-5), "", 24, TextAnchor.MiddleCenter);
        message = Label("Message", bottom, Vector2.zero, new Vector2(1,.5f), new Vector2(12,5), new Vector2(-12,0), "", 18, TextAnchor.MiddleCenter);

        dialogue = Block("Dialogue shade", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, shade);
        RectTransform d = Block("Dialogue card", dialogue, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(-460,-180), new Vector2(460,180), panel);
        RectTransform art = Block("Portrait", d, new Vector2(0,0), new Vector2(0,1), new Vector2(18,18), new Vector2(286,-18), Color.gray);
        if (merchantPortrait != null) { Image img = art.GetComponent<Image>(); img.sprite = merchantPortrait; img.preserveAspect = true; img.color = Color.white; }
        speaker = Label("Speaker", d, new Vector2(0,1), new Vector2(1,1), new Vector2(314,-72), new Vector2(-25,-20), "Торговец", 31);
        speaker.color = accent; speaker.fontStyle = FontStyle.Bold;
        dialogueText = Label("Dialogue", d, new Vector2(0,0), new Vector2(1,1), new Vector2(314,93), new Vector2(-25,-82), "", 26);
        nextText = Btn("Next", d, new Vector2(1,0), new Vector2(1,0), new Vector2(-234,22), new Vector2(-25,79), "Далее", () => { if (game != null) game.AdvanceStory(); });

        result = Block("Result shade", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, shade);
        RectTransform end = Block("Result card", result, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(-280,-188), new Vector2(280,188), panel);
        resultTitle = Label("Result", end, new Vector2(0,1), new Vector2(1,1), new Vector2(20,-100), new Vector2(-20,-18), "", 42, TextAnchor.MiddleCenter);
        resultDetail = Label("Details", end, new Vector2(0,0), new Vector2(1,1), new Vector2(30,105), new Vector2(-30,-105), "", 23, TextAnchor.MiddleCenter);
        Btn("Restart", end, new Vector2(.5f,0), new Vector2(.5f,0), new Vector2(-166,25), new Vector2(166,84), "Играть снова", () => { if (game != null) game.Restart(); });
        SetActive(menu);
    }
    private void SetActive(RectTransform active)
    {
        foreach (RectTransform p in new[] { menu, gameplay, dialogue, result }) p.gameObject.SetActive(p == active);
    }
    public void ShowMenu(float best) { SetActive(menu); record.text = best > 0 ? $"Лучшее время: {best:F1} с" : "Рекорд пока не установлен"; }
    public void ShowGameplay() { SetActive(gameplay); }
    public void ShowDialogue(string name, string line, bool last)
    { SetActive(dialogue); speaker.text = name; dialogueText.text = line; nextText.text = last ? "Продолжить" : "Далее"; }
    public void ShowResult(bool won, string detail)
    {
        SetActive(result); resultTitle.text = won ? "Победа!" : "Поражение";
        resultTitle.color = won ? accent : Color.white;
        resultDetail.text = detail + (game != null && won ? $"\nВремя: {game.PlayTime:F1} с\nРекорд: {game.Best:F1} с" : "");
    }
    private void LateUpdate()
    {
        if (game == null || !game.IsPlaying || game.Cart == null || game.Player == null) return;
        Inventory bag = game.Player.Inventory;
        if (bag == null) return;
        float ratio = Mathf.Clamp01(game.Cart.Durability / game.Cart.Maximum);
        durability.text = $"Прочность: {game.Cart.Durability:F0} / {game.Cart.Maximum:F0}";
        healthFill.rectTransform.anchorMax = new Vector2(ratio, 1);
        healthFill.color = Color.Lerp(Color.gray, accent, ratio);
        inventory.text = $"Капуста: {bag.Total(ItemKind.Cabbage)}   Материалы: {bag.Total(ItemKind.Repair)}\nРюкзак: {bag.Count} / {bag.Capacity}";
        progress.text = $"Доставлено: {game.Delivered} / {game.Goal}";
        prompt.text = game.Player.Target != null ? "[E] " + game.Player.Target.Prompt : "Подойди к сундуку или тележке";
        message.text = game.Message ?? "";
    }
}
