using UnityEngine;

public sealed class Cart : Interactable
{
    [SerializeField, Min(1)] private float maxDurability = 120f;
    [SerializeField, Min(0.1f)] private float decayInterval = 2f;
    [SerializeField, Min(0.01f)] private float decayAmount = 2f;
    [SerializeField, Min(0)] private float repairPerUnit = 18f;
    private float elapsed;
    public float Maximum => Mathf.Max(1f, maxDurability);
    public float Durability { get; private set; }
    public override string Prompt => "Передать все предметы тележке";
    public void ResetCart() { Durability = Maximum; elapsed = 0f; }
    public void Tick(float dt, GameSession game)
    {
        if (game == null || !game.IsPlaying) return;
        elapsed += dt;
        float interval = Mathf.Max(0.1f, decayInterval);
        while (elapsed >= interval && game.IsPlaying)
        {
            elapsed -= interval;
            Durability = Mathf.Max(0, Durability - Mathf.Max(0.01f, decayAmount));
            if (Durability <= 0f) game.Finish(false);
        }
    }
    public override void Interact(Inventory inventory, GameSession game)
    {
        if (inventory == null || game == null || !game.IsPlaying) return;
        if (inventory.Count == 0) { game.Notify("Рюкзак пуст."); return; }
        inventory.Deliver(out int cabbage, out int repair);
        Durability = Mathf.Min(Maximum, Durability + repair * Mathf.Max(0f, repairPerUnit));
        game.Notify("Доставлено: " + cabbage + " капусты, " + repair + " материалов.");
        game.Deliver(cabbage);
    }
}
