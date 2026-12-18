using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GameSession : MonoBehaviour
{
    private enum State { Menu, Intro, Playing, Outro, Finished, Invalid }
    [SerializeField, Min(1)] private int cabbageGoal = 8;
    [SerializeField] private Cart cart;
    [SerializeField] private ChestSpawner spawner;
    [SerializeField] private PlayerMotor player;
    [SerializeField] private GameHud hud;
    private State state;
    private float playTime, messageTime;
    private bool won;
    private int storyIndex;
    public int Delivered { get; private set; }
    public int Goal => Mathf.Max(1, cabbageGoal);
    public bool IsPlaying => state == State.Playing;
    public float PlayTime => playTime;
    public Cart Cart => cart;
    public PlayerMotor Player => player;
    public string Message { get; private set; }
    private const string BestKey = "CabbageRescue.BestSeconds";
    public float Best => PlayerPrefs.GetFloat(BestKey, 0f);

    private void Start()
    {
        if (hud == null || cart == null || player == null || spawner == null)
        {
            state = State.Invalid;
            Debug.LogError("GameSession: отсутствуют ссылки в Inspector.");
            if (hud != null) hud.ShowResult(false, "Ошибка настройки сцены. Проверьте Inspector.");
            return;
        }
        cart.ResetCart();
        ShowMenu();
    }
    public void ShowMenu() { state = State.Menu; hud.ShowMenu(Best); }
    public void Begin()
    {
        if (state != State.Menu) return;
        if (!spawner.Spawn(Goal))
        {
            state = State.Invalid;
            hud.ShowResult(false, "Недостаточно точек спавна для цели или не настроены предметы.");
            return;
        }
        cart.ResetCart();
        storyIndex = 0;
        state = State.Intro;
        ShowStory();
    }
    private void ShowStory()
    {
        if (state == State.Intro)
        {
            string[] lines = { "О нет! Моя тележка разваливается, а капуста разбросана по сундукам!",
                "Спаси урожай: принеси мне капусту и ремонтные материалы, пока тележка ещё цела." };
            hud.ShowDialogue("Торговец", lines[storyIndex], storyIndex == lines.Length - 1);
        }
        else if (state == State.Outro)
        {
            string[] lines = won
                ? new[] { "Ура! Вся капуста спасена, и тележка ещё держится!", "Спасибо, герой! Теперь можно снова отправляться на рынок." }
                : new[] { "Ой… тележка не выдержала.", "Попробуем ещё раз? Бери материалы, чтобы выиграть больше времени." };
            hud.ShowDialogue("Торговец", lines[storyIndex], storyIndex == lines.Length - 1);
        }
    }
    public void AdvanceStory()
    {
        if (state != State.Intro && state != State.Outro) return;
        if (++storyIndex < 2) { ShowStory(); return; }
        if (state == State.Intro) { state = State.Playing; hud.ShowGameplay(); }
        else { state = State.Finished; hud.ShowResult(won, won ? "Урожай спасён!" : "Тележка разрушилась."); }
    }
    private void Update()
    {
        if (!IsPlaying) return;
        playTime += Time.deltaTime;
        if (messageTime > 0f) { messageTime -= Time.deltaTime; if (messageTime <= 0f) Message = ""; }
        cart.Tick(Time.deltaTime, this);
    }
    public void Notify(string message) { Message = message; messageTime = 3f; }
    public void Deliver(int count)
    {
        if (!IsPlaying) return;
        Delivered += Mathf.Max(0, count);
        if (Delivered >= Goal) Finish(true);
    }
    public void Finish(bool victory)
    {
        if (!IsPlaying) return;
        won = victory;
        if (won && (Best <= 0 || playTime < Best))
        {
            PlayerPrefs.SetFloat(BestKey, playTime);
            PlayerPrefs.Save();
        }
        state = State.Outro;
        storyIndex = 0;
        ShowStory();
    }
    public void Restart()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.buildIndex >= 0) SceneManager.LoadScene(scene.buildIndex);
        else SceneManager.LoadScene(scene.name);
    }
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
