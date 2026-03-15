using UnityEngine; //유니티 기능을 쓰기 위한 선언

public class BattleStateController : MonoBehaviour // monibehaviour은 부모객체로써 유니티 오브젝트에 붙일 수 있음
{
    public enum BattleState  
    {
        Normal,
        Sequence
    }

    [SerializeField] private BattleState currentState = BattleState.Normal; //SerializeField는 private 여도 inpecter에 보임

    public BattleState CurrentState => currentState; //읽기 전용 객체

    public bool IsNormalState()
    {
        return currentState == BattleState.Normal;
    }

    public bool IsSequenceState()
    {
        return currentState == BattleState.Sequence;
    }

    public void SetNormalState()
    {
        currentState = BattleState.Normal;
        Debug.Log("Battle State -> Normal"); //Debug.Log는 콘솔에 문장을 출력함
    }

    public void SetSequenceState()
    {
        currentState = BattleState.Sequence;
        Debug.Log("Battle State -> Sequence"); //게임의 현재 상태를 저장하고, 확인하고, 바꾸는 스크립트
    }
}