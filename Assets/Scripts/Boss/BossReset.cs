using UnityEngine;

public class BossReset : MonoBehaviour, IResettable
{
    private Vector3 _initPosition;
    private BossHealth _health;
    //이 클래스안에서는(private) _health는 BossHealth클래스의 변수임을 선언. 
    private BossAI _ai;

    private void Awake()
    {
        _initPosition = transform.position;
        _health = GetComponent<BossHealth>();
        // _health에 BossHealth객체의 메모리 주소를 저장. 
        // 객체 자체를 저장하는 것이 아니라 메모리 주소를 저장해야 복사할 때 BossHealth객체의 주소를 참조하게끔 모든 변수/메서드에 반영됨. 
        // 객체 자체를 대입하면, 복사본의 체력을 깎을 때 원본은 안깎이는 버그 발생. 원본과 복사본의 메모리 주소가 다르기 때문. 
        // BossHealth 스크립트를 게임오브젝트에 붙이면 별개의 BossHealth오브젝트가 생성. 
        // GetComponent 명령어는 <스크립트 컴포넌트>객체의 주소를 저장하는 명령어. 
        _ai = GetComponent<BossAI>();
    }

    public void Reset()
    {
        transform.position = _initPosition;
        _health.Reset();
        _ai.OnReset();
        gameObject.SetActive(true);
        Debug.Log("[BossReset] 보스 리셋");
    }
}