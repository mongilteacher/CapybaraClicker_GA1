# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 프로젝트 개요

카피바라 테마의 **2D 클리커(방치형) 게임**을 만드는 Unity 프로젝트입니다. 현재는 초기 단계로, 아트·UI 프리팹·씬 골격은 갖춰져 있지만 게임 로직 스크립트는 아직 없습니다(`Assets/01_Script/Test.cs`는 비어 있는 템플릿입니다).

- **Unity 버전**: `6000.3.22f1` (Unity 6.3) — `ProjectSettings/ProjectVersion.txt`
- **렌더 파이프라인**: URP 2D (`Assets/Settings/UniversalRP.asset`, `Renderer2D.asset`)
- **입력**: Input System 패키지 사용 (`activeInputHandler: 1` = 신규 Input System 전용). 레거시 `UnityEngine.Input` API는 동작하지 않으므로 `UnityEngine.InputSystem`을 사용하세요. 기본 액션 에셋: `Assets/Settings/InputSystem_Actions.inputactions`
- **UI/텍스트**: uGUI + TextMesh Pro. 폰트 SDF 에셋은 `Assets/06_Font/` (LilitaOne — 영문/숫자, ONE-Mobile-POP — 한글)
- **테스트**: `com.unity.test-framework` 설치됨, 아직 테스트 어셈블리(`.asmdef`)나 테스트 코드는 없음. 현재 모든 스크립트는 기본 `Assembly-CSharp`로 컴파일됩니다.

## 명령어

이 프로젝트는 Unity 에디터 중심으로 작업하며 별도의 빌드 스크립트/린터는 없습니다.

- 열기: Unity Hub에서 `6000.3.22f1`로 프로젝트 폴더를 엽니다.
- 에디터 연동: 이 환경에는 `unity-editor-mcp` MCP 서버가 연결되어 있어, 에디터 상태 확인·재컴파일·플레이 모드·씬/프리팹 조작을 MCP 도구로 수행할 수 있습니다. 스크립트 수정 후에는 재컴파일하고 콘솔 에러를 확인하세요.
- 커맨드라인 테스트 실행(테스트 추가 후, 에디터가 같은 프로젝트를 열고 있지 않을 때):
  ```
  Unity.exe -batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults.xml
  ```
  단일 테스트는 `-testFilter <전체.테스트.이름>`을 추가합니다. PlayMode 테스트는 `-testPlatform PlayMode`.

## 에셋 구조 규칙

`Assets/` 아래는 번호 접두사 폴더로 구분합니다. 새 에셋은 해당 폴더에 넣으세요.

| 폴더 | 내용 |
|---|---|
| `00_Scene` | `GameScene.unity` (메인 씬) |
| `01_Script` | C# 스크립트 |
| `02_Prefab/Ingame` | 월드 오브젝트: `Capybara`, `Duck`, `Stage`, `DamageFloater` |
| `02_Prefab/UI` | `HUD`, `UI_Login`, `UI_AttendancePopup`, `UI_UpgradeItem` |
| `03_Sprite/Ingame`, `03_Sprite/UI/{Login,Main,Attendance,Icon}` | 스프라이트 (UI는 화면별 하위 폴더) |
| `04_Animation` | `Capybara`/`Duck` 애니메이터 컨트롤러 + Idle 클립 |
| `05_Audio` | BGM(`Capybara_Hot_Spring.mp3`), 클릭 효과음(`Click.wav`) |
| `06_Font` | TMP 폰트 에셋/머티리얼 |
| `07_Data` | 게임 데이터용 (현재 비어 있음 — ScriptableObject 등 데이터 에셋 위치로 예상) |

네이밍 관례: UI 프리팹은 `UI_` 접두사, 스프라이트는 화면/용도 접두사(`Login_`, `Main_`, `Attend_`, `UI_ic_`, `Spr_deco_`)를 사용합니다.

## 씬/게임 구조

`GameScene`은 구분용 빈 오브젝트로 계층을 나눕니다: `--- Manger ---`, `--- Game ---`, `--- Click ---`, `--- UI ---`, `--- Sound ---`(`BGM` 포함). 매니저·게임 오브젝트·클릭 처리·UI·사운드를 각 구분선 아래에 배치하는 구조입니다.

프리팹·스프라이트로 미루어 본 기획 기능:
- 카피바라를 클릭해 데미지를 주고 `DamageFloater`로 데미지 숫자 표시
- 재화: 골드(`UI_ic_gold`), 젬(`UI_ic_gem`) — HUD의 재화 표시
- 스탯: DMG(클릭 데미지), DPS(자동 데미지) — `Main_StatPill_Dmg/Dps`
- 업그레이드 목록(`UI_UpgradeItem`) — 오리, 농장, 모자, 오렌지, 온천(`UI_ic_upg_*`); 오리(`Duck`)는 자동 공격 유닛으로 추정
- 로그인 화면(`UI_Login`, 이메일/비밀번호 입력 + 로딩 바)
- 7일 출석 보상 팝업(`UI_AttendancePopup`, Done/Ready/Wait 셀 상태 + 7일차 특별 패널)

## 주의 사항

- `ProjectSettings/EditorBuildSettings.asset`의 빌드 씬 목록이 존재하지 않는 `Assets/Scenes/SampleScene.unity`를 가리키고 있습니다. 빌드 전에 `Assets/00_Scene/GameScene.unity`로 교체해야 합니다.
- 에셋을 이동/이름 변경할 때는 `.meta` 파일을 함께 옮기거나 에디터(또는 MCP)를 통해 처리해 GUID 참조가 깨지지 않게 하세요.
- `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `obj/`, `*.csproj`, `*.sln`은 Unity가 생성하는 파일이므로 직접 수정하지 마세요.
