using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Inventory))]
public sealed class PlayerMotor : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float speed = 5.5f;
    [SerializeField] private GameSession game;
    private Rigidbody body;
    private Inventory inventory;
    private Vector3 direction;
    private readonly HashSet<Interactable> nearby = new HashSet<Interactable>();
    public Inventory Inventory => inventory;
    public Interactable Target { get; private set; }
    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        inventory = GetComponent<Inventory>();
    }
    private void Update()
    {
        if (game == null || !game.IsPlaying) { direction = Vector3.zero; Target = null; return; }
        direction = Vector3.ClampMagnitude(new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")), 1);
        nearby.RemoveWhere(x => x == null || !x.isActiveAndEnabled);
        float best = float.MaxValue;
        Target = null;
        foreach (Interactable target in nearby)
        {
            float distance = (target.transform.position - transform.position).sqrMagnitude;
            if (distance < best) { best = distance; Target = target; }
        }
        if (Input.GetKeyDown(KeyCode.E) && Target != null) Target.Interact(inventory, game);
    }
    private void FixedUpdate()
    {
        if (body == null || game == null || !game.IsPlaying) return;
        body.MovePosition(body.position + direction * Mathf.Max(0.1f, speed) * Time.fixedDeltaTime);
    }
    private void OnTriggerEnter(Collider other)
    {
        Interactable target = other.GetComponentInParent<Interactable>();
        if (target != null && other.isTrigger) nearby.Add(target);
    }
    private void OnTriggerExit(Collider other)
    {
        Interactable target = other.GetComponentInParent<Interactable>();
        if (target != null && other.isTrigger) nearby.Remove(target);
    }
}
