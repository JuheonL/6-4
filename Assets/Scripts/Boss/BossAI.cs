using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(BossHealth))]
[RequireComponent(typeof(BossReset))]
public class BossAI : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 3.5f;
    public float reachThreshold = 0.5f;

    private NavMeshAgent _agent;
    private IHealth _health;
    // _health는 IHealth 인터페이스를 따르는 변수임을 선언. 
    private List<IBossSensor> _sensors = new List<IBossSensor>();

    private enum BossState { Idle, MovingToSound, Dead }
    private BossState _state = BossState.Idle;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = moveSpeed;
        _health = GetComponent<BossHealth>();

        // 같은 GameObject의 모든 센서 수집
        _sensors.AddRange(GetComponents<IBossSensor>());
    }

    private void OnEnable()
    {
        foreach (var sensor in _sensors)
            sensor.OnTargetDetected += SetTarget;
    }

    private void OnDisable()
    {
        foreach (var sensor in _sensors)
            sensor.OnTargetDetected -= SetTarget;
    }

    private void Update()
    {
        if (_state == BossState.Dead) return;

        foreach (var sensor in _sensors)
            sensor.Tick();

        UpdateMovement();
    }

    private void SetTarget(Vector3 pos)
    {
        if (_state == BossState.Dead) return;
        _state = BossState.MovingToSound;
        _agent.SetDestination(pos);
    }

    private void UpdateMovement()
    {
        if (_state != BossState.MovingToSound) return;
        if (!_agent.hasPath) return;

        if (_agent.remainingDistance <= reachThreshold)
        {
            _state = BossState.Idle;
            _agent.ResetPath();
        }
    }

    // BossHealth가 호출
    public void OnDead()
    {
        _state = BossState.Dead;
        _agent.isStopped = true;
        Debug.Log("[BossAI] 사망");
        // TODO: 사망 연출
    }

    // BossReset이 호출
    public void OnReset()
    {
        _state = BossState.Idle;
        _agent.isStopped = false;
        _agent.ResetPath();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.2f);
        Gizmos.DrawSphere(transform.position, 2f);
    }
}