사용자의 요청으로 작성됨

# Workspace Agent Guidelines

## 에이전트 모듈 구조

- 특정 Agent에 부착되어 동작하는 기능이 `ModuleOwner` 또는 다른 Agent 모듈을 필요로 한다면 `IModule`로 구현한다.
- `ModuleOwner`는 직렬화 필드나 `GetComponent`로 가져오지 않는다. `Initialize(ModuleOwner owner)`의 인자로 전달받아 비직렬화 런타임 필드에 보관한다.
- 모듈 사이의 의존성은 `Initialize`에서 `owner.GetModule<T>()`로 한 번 조회해 캐싱한다.
- 외부 시스템이 Agent 기능에 접근할 때도 `GetComponent` 대신 `ModuleOwner.GetModule<T>()`를 우선 사용한다.
- 프레임 단위 판정이나 피격 처리처럼 자주 실행되는 경로에서는 `GetComponent`를 반복 호출하지 않는다. 초기화 시점에 의존성을 가져오고, 대상별 조회가 불가피하면 결과를 캐싱한다.
- 공격 판정, 시각 효과 출력, 피해 적용은 각각 독립된 책임으로 분리하고 이벤트 구독으로 연결한다.
- KYM 전투 구조에 피해를 전달할 때는 대상의 `IDamageable.ApplyDamage(DamageData)` 경계를 사용한다.

## 협업 범위

- 다른 작업자의 기존 구조는 필요한 연결 지점만 최소한으로 수정한다.
- 호환용 컴포넌트가 필요하면 기존 참조를 깨지 않도록 유지하면서 내부 구현을 모듈 구조에 연결한다.

