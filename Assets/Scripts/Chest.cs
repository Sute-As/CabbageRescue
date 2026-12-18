using UnityEngine;

public sealed class Chest : Interactable
{
    [SerializeField] private Animator lidAnimator;
    [SerializeField] private ItemData item;
    [SerializeField] private GameObject availableMarker;
    private bool opened, collected;
    public override string Prompt => collected ? (opened ? "Закрыть пустой сундук" : "Открыть пустой сундук")
        : (opened ? "Закрыть сундук" : "Открыть сундук");
    public void Initialize(ItemData content)
    {
        item = content;
        opened = collected = false;
        if (availableMarker != null) availableMarker.SetActive(item != null);
        Animate();
    }
    private void Animate()
    {
        if (lidAnimator != null && lidAnimator.runtimeAnimatorController != null)
            lidAnimator.SetBool("Open", opened);
    }
    public override void Interact(Inventory inventory, GameSession game)
    {
        if (game == null || !game.IsPlaying || inventory == null) return;
        opened = !opened;
        // A closed chest still retains the item. On the next opening it can be collected.
        if (opened && !collected && item != null)
        {
            if (inventory.TryAdd(item))
            {
                collected = true;
                if (availableMarker != null) availableMarker.SetActive(false);
                game.Notify("Получено: " + item.DisplayName);
            }
            else game.Notify("Рюкзак полон! Предмет остался в сундуке.");
        }
        else if (opened && collected) game.Notify("Сундук пуст.");
        Animate();
    }
}
