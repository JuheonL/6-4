using UnityEngine;
using System;

public class FootstepSensor : MonoBehaviour, IBossSensor
{
    [Header("감지 설정")]
    public float detectionRange = 5f;
    public float checkInterval = 0.2f;
    public LayerMask playerLayer;

    public event Action<Vector3> OnTargetDetected;

    private float _lastCheck;

    public void Tick()
    {
        if (Time.time - _lastCheck < checkInterval) return;
        _lastCheck = Time.time;

        Collider[] hits = Physics.OverlapSphere(
            transform.position, detectionRange, playerLayer);

        if (hits.Length == 0) return;

        OnTargetDetected?.Invoke(hits[0].transform.position);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.2f);
        Gizmos.DrawSphere(transform.position, detectionRange);
    }
}