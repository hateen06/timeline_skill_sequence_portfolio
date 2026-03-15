using UnityEngine; //유니티 기능을 쓰기 위한 선언
using UnityEngine.Playables; //PlayableDirector를 쓰기 위해 선언
public class SkillSequenceController : MonoBehaviour // monibehaviour은 부모객체로써 유니티 오브젝트에 붙일 수 있음
{
    [SerializeField] private BattleStateController battleStateController; //참조변수 : 다른스크립트를 참조
    [SerializeField] private PlayableDirector playableDirector; //timeline_director에 있는 PlayableDiretor 연결
    private void OnEnable() //Timeline이 끝나면 내가 만든 함수도 같이 실행되게 등록
    {
        if (playableDirector != null)
        {
            playableDirector.stopped += OnTimelineStopped; //+=등록
        }
    }
    private void OnDisable()
    {
        if (playableDirector != null)
        {
            playableDirector.stopped -= OnTimelineStopped; //-=해제
        }
    }
    public void StartSkillSequnce() //버튼을 눌렀을 때 실행
    {
        if (battleStateController == null)
        {
            Debug.LogWarning("BattleStateController is not assigned.");
            return;
        }
        if (playableDirector == null) //PlayableDirector 연결이 비어 있는지 검사, 오류 검사
        {
            Debug.LogWarning("PlayableDirector is not assigned.");
            return;
        }
        if (!battleStateController.IsNormalState())//Sequence 상태에서 버튼을 누르면 실행을 못하게 막는 !함수, 상태 확인
        {
            Debug.Log("Cannot start sequence. Current state is not Normal."); 
            return ;
        }
        battleStateController.SetSequenceState();

        playableDirector.time = 0; //Timeline 처음부터 다시 재생
        playableDirector.Play();

        Debug.Log("Skill Sequence Start");
    }
    public void EndSkilSequence() //종료 함수
    {
        if (battleStateController == null)
        {
            Debug.LogWarning("BattleStateController is not assigned.");
            return;
        }
        if (!battleStateController.IsNormalState()) //지금 Sequence 상태가 아닐 때는 굳이 종료 처리하지 않게 막는 것
        {
            return;
        }
        battleStateController.SetNormalState();
        Debug.Log("Skill Sequence End");
    }
    private void OnTimelineStopped(PlayableDirector director) //Timeline 종료 감지
    {
        EndSkilSequence();
    }
}