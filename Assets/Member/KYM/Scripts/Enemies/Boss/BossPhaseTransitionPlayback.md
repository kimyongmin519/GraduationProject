사용자의 요청으로 작성됨

# BossPhaseTransitionPlayback

페이즈 전환 애니메이션의 재생과 종료 정리를 담당하는 일반 C# 객체다. MonoBehaviour나 SO가 아니므로 인스펙터에 추가하지 않는다.

- `BossPhaseModule`: 체력 조건, 공격 중단 여부, 전환 중 무적, 새 페이즈 효과 적용을 담당한다.
- `BossPhaseTransitionAction`: BT 전환 분기에서 Playback을 생성하고 실행 결과를 확인한다.
- `BossPhaseTransitionPlayback`: 전환 애니메이션을 재생하고 이동 제어와 이벤트 구독을 정리한다.

`Start()`는 이동·추격 보정을 잠시 멈추고, 진입할 페이즈의 `TransitionAnimation`을 `AgentRenderer.PlayClip()`으로 재생한다. 렌더러는 계속 활성화되므로 루트 모션은 유지된다.

`HandleAnimationEnd()`는 해당 전환 상태에서 발생한 `AgentTrigger.OnAnimationEndDetailed` 이벤트를 확인해 `Finished`를 표시한다. BT 액션은 이를 확인하고 모듈에 페이즈 적용을 요청한다.

`Dispose()`는 종료 이벤트 구독을 해제하고 이전 이동·추격 보정 상태를 복구한다. 정상 완료뿐 아니라 사망, 비활성화, 전환 취소 때도 정리된다.

분리한 이유는 전환 한 번에 필요한 임시 상태와 복구 책임을 한 객체로 묶기 위해서다. 페이즈 규칙을 처리하거나 새 페이즈를 직접 적용하지 않는다.
