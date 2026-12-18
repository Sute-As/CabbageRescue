using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 10, -9);
    [SerializeField] private float followSpeed = 9f;

    private void LateUpdate()
    {
        if (target == null)
            return;

        transform.position = Vector3.Lerp(
            transform.position,
            target.position + offset,
            1f - Mathf.Exp(-followSpeed * Time.deltaTime)
        );
    }
}