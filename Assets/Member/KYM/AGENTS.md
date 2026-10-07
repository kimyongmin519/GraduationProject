# Repository Guidelines

## 적용 범위
이 가이드는 `Assets/Member/KYM/` 폴더와 모든 하위 폴더에만 적용한다. 아래 경로는 별도 설명이 없으면 KYM 폴더를 기준으로 한다. 작업과 무관한 기존 변경 사항은 보존한다.

## 프로젝트 구조와 모듈 구성
- `Scripts/`: 게임플레이 C# 코드. `Player`, `Agents`, `CombatSystem`, `CoreSystem`으로 기능을 구분한다.
- `00.Scenes/KYM_TestScene.unity`: 로컬 개발과 플레이 검증에 사용하는 씬이다.
- `01.Graphics/`: 그래픽 리소스를 관리한다.
- `03.GameModules/`: 게임플레이 데이터와 프리팹 등 관련 에셋을 관리한다.
- 공용 기능은 저장소의 `Assets/GGMLib/`에 있는 모듈·이벤트·데이터베이스·풀링 시스템을 참고한다. 에디터 전용 코드는 `Editor/` 폴더에 배치하고 런타임 코드와 분리한다.

## 빌드·테스트·개발 방법
`ProjectSettings/ProjectVersion.txt`에 지정된 Unity **6000.3.16f1**을 사용한다.

- Unity Hub에서 프로젝트를 열고 `KYM_TestScene`을 실행해 동작을 확인한다.
- **File > Build Profiles**에서 대상 플랫폼을 선택하고 빌드한다. 현재 별도의 명령줄 빌드 메서드는 없다.
- 자동화 테스트는 **Window > General > Test Runner**에서 실행한다.
- 명령줄 테스트는 저장소 루트에서 실행한다. PowerShell의 `$unity`에는 설치된 Unity 실행 파일 경로를 지정한다.

  ```powershell
  & $unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/editmode-results.xml -logFile Logs/editmode.log
  ```

  런타임 테스트는 `EditMode`를 `PlayMode`로 바꾼다.
- 제출 전 저장소 루트에서 `git diff --check -- Assets/Member/KYM`을 실행해 공백 오류를 확인한다.

## 코드 스타일과 이름 규칙
들여쓰기는 공백 4칸, 중괄호는 별도 줄을 사용한다. 네임스페이스는 `Member.KYM.Scripts.Player`처럼 폴더 구조에 맞춘다.
타입과 메서드는 PascalCase, 인터페이스는 `I` 접두사, ScriptableObject는 `SO` 접미사를 사용한다. 직렬화 필드는 camelCase, 비공개 런타임 필드는 `_camelCase`로 작성한다. 파일명은 주요 타입명과 일치시키고 주변 코드의 스타일을 따른다. 현재 저장소 공통 포매터 설정은 없다.

## 코드 구조 작성 시 유의사항
항상 SOLID원칙에 의거해서 코드 구조를 작성하며 만약 SOLID를 준수하기 위한 모듈이나 코드 패턴이 필요하다면 사용자에게 질문해 제안을 제시한다.
