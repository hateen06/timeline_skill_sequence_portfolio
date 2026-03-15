using UnityEngine; //유니티 기능을 쓰기 위한 선언
public class SkillSequenceController : MonoBehaviour // monibehaviour은 부모객체로써 유니티 오브젝트에 붙일 수 있음
{
    [SerializeField] private BattleStateController battleStateController; //참조변수 : 다른스크립트를 참조
    public void StartSkillSequnce() //버튼을 눌렀을 때 실행
    {
        if (battleStateController == null)
        {
            Debug.LogWarning("BattleStateController is not assigned.");
            return;
        }
        if (!battleStateController.IsNormalState()) //Sequence 상태에서 버튼을 누르면 실행을 못하게 막는 !함수, 상태 확인
        {
            Debug.Log("Cannot start sequence. Current state is not Normal.");
            return;
        }
        battleStateController.SetSequenceState();
        Debug.Log("Skill Sequence Start"); //시작 로그
    }
    public void EndSkilSequence() //종료 함수
    {
        if (battleStateController == null)
        {
            Debug.LogWarning("BattleStateController is not assigned.");
            return;
        }
        battleStateController.SetNormalState();
        Debug.Log("Skill Sequence End");
    }
}