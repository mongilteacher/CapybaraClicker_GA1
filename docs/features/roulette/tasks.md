# 룰렛 태스크 분해

`spec-fixed.md`와 `adr.md`를 바탕으로 수직 슬라이싱 원칙에 따라 나눈 태스크다.

- 태스크 하나가 Domain부터 UI까지 필요한 만큼만 관통한다. 태스크가 끝날 때마다 Play에서 눈으로 확인할 수 있는 동작이 하나 생긴다.
- 앞 태스크의 결과를 쓰는 순서로 놓았다. 위에서부터 차례로 진행한다.
- 완료 조건은 Given-When-Then으로 적는다. **EditMode 테스트**는 `Assets/01_Script/Tests/Editor/Roulette/RouletteTests.cs`에서 확인한다. 테스트로 확인할 수 없는 것은 **Play로 확인**에 따로 적는다.

| # | 제목 | 화면에서 보여 줄 수 있는 동작 | 앞 태스크 |
| --- | --- | --- | --- |
| 1 | 룰렛 창을 열어 6칸 보상 보기 | HUD 버튼으로 창을 열고 닫는다. 휠 6칸의 아이콘·개수와 남은 횟수가 보이고, 창이 열린 동안 뒤가 눌리지 않는다 | 없음 |
| 2 | 룰렛을 돌려 보상 받기 | 돌리기를 누르면 휠이 약 3초 돌아 당첨 칸에 멈추고 재화가 는다. 하루 횟수를 다 쓰면 더 돌릴 수 없다 | 1 |
| 3 | 남은 횟수를 계정마다 저장하고 자정에 초기화하기 | 게임을 다시 켜도 남은 횟수가 유지되고, 다음 날에는 다시 가득 찬다. 시계를 되돌리면 초기화되지 않는다 | 2 |

## 시작 전에

- `CLAUDE.md`의 "만들지 않는 것"에서 룰렛을 뺀다. 이 작업은 `docs` 커밋으로 따로 한다.

## 커밋 순서

ADR은 `refactor`(시계 이동) → `fix`(`Clicker`) → `feat`(룰렛) 순서를 적었다. 이 문서에서는 태스크 순서에 맞춰, 각 태스크에서 먼저 필요한 쪽을 앞에 둔다.

1. 태스크 1: `fix`(`Clicker`가 UI 위 입력 무시) → `feat`(태스크 1)
2. 태스크 2: `refactor`(`IClock`·`LocalClock`을 `Core/Time`으로 이동) → `feat`(태스크 2)
3. 태스크 3: `feat`(태스크 3)

---

## 태스크 1. 룰렛 창을 열어 6칸 보상 보기

### 설명

HUD의 룰렛 버튼으로 룰렛 창을 열고 닫는다. 휠 6칸에 보상표의 재화 아이콘과 개수를 채우고, 남은 횟수를 "남은 횟수: 3/3"으로 보여 준다. 아직 돌리기는 동작하지 않는다. 창이 열려 있는 동안 뒤의 카피바라와 HUD 버튼은 눌리지 않는다.

- 4.Domain: `RouletteSlotSpec`(재화 종류·개수·가중치), `RouletteTableSO`(칸 6개, 하루 횟수), `Roulette`(보상표를 검사해 들고 있는 데까지), `IReadOnlyRoulette`
- 3.Manager: `RouletteManager`(`--- Manager ---` 아래 배치, 보상표 연결, `Get()`으로 `IReadOnlyRoulette` 제공)
- 데이터: `Assets/07_Data/RouletteTable.asset`
  - 칸 0~5: 젬 1·2·3·5·10·30
  - 가중치: 35·25·18·12·7·3
  - 하루 횟수: 3
- UI:
  - `UI_RouletteButton`: 누르면 팝업을 켠다.
  - `UI_RoulettePopup`: `CloseButton`으로 끈다. `GemIcon0~5`·`Amount0~5`와 `RemainingText`를 채운다.
  - 골드 칸은 `UI_ic_gold.png`, 젬 칸은 `UI_ic_gem.png`를 쓴다.
- 입력 차단 (`fix` 커밋으로 분리):
  - `Clicker`에 "포인터가 UI 위면 무시" 검사를 넣는다.
  - 룰렛 팝업과 출석 팝업의 `Panel`이 화면 전체를 덮고 터치를 받게 한다.

### 완료 조건

**EditMode 테스트**

- Given 칸 6개짜리 올바른 보상표(하루 횟수 3), When `Roulette`을 만들면, Then 칸 0~5의 보상을 표 순서대로(젬 1, 2, 3, 5, 10, 30) 돌려주고 하루 횟수는 3이다.
- Given 칸이 6개가 아닌 보상표(5개 또는 7개), When `Roulette`을 만들면, Then 예외가 난다.
- Given 골드·젬이 아닌 재화(`Ruby`)가 있는 보상표, When `Roulette`을 만들면, Then 예외가 난다.
- Given 하루 횟수가 0인 보상표, When `Roulette`을 만들면, Then 예외가 난다.
- Given 어떤 칸의 개수나 가중치가 0인 보상표, When `Roulette`을 만들면, Then 예외 없이 만들어진다. 스펙이 허용한 값이고, 당첨 제외는 태스크 2에서 다룬다.

**Play로 확인**

- Given GameScene에 로그인해 들어온 상태, When HUD 상단 오른쪽의 룰렛 버튼을 누르면, Then 룰렛 창이 열린다.
- Given 룰렛 창이 열린 상태, When `CloseButton`을 누르면, Then 창이 닫히고 버튼으로 다시 열 수 있다.
- Given 룰렛 창이 열린 상태, When 휠을 보면, Then 칸 0~5에 젬 아이콘과 1·2·3·5·10·30이 보이고 `RemainingText`는 "남은 횟수: 3/3", `MessageText`는 비어 있다.
- Given 보상표의 칸 하나를 골드 500으로 바꾼 상태, When 창을 열면, Then 그 칸에 골드 아이콘과 500이 보인다.
- Given 룰렛 창이 열린 상태, When 창 뒤의 카피바라 자리나 HUD의 출석 버튼 자리를 누르면, Then 카피바라가 맞지 않고 출석 창도 열리지 않는다. 창 바깥을 눌러도 룰렛 창은 닫히지 않는다.
- Given 출석 창이 열린 상태, When 창 뒤의 카피바라 자리나 룰렛 버튼 자리를 누르면, Then 카피바라가 맞지 않고 룰렛 창도 열리지 않는다.
- Given 룰렛 창이 열린 상태, When 몇 초 기다리면, Then 오리의 자동 공격과 골드 증가는 계속된다.
- Given `RouletteManager`에 보상표가 연결되지 않았거나 칸이 6개가 아닌 상태, When Play를 누르면, Then Console에 원인을 적은 예외가 난다.
- 세로 화면(1080×2400)에서 숫자가 칸을 넘지 않는다.

---

## 태스크 2. 룰렛을 돌려 보상 받기

### 설명

`SpinButton`을 누르면 그 순간 횟수를 쓰고 당첨 칸을 정해 재화를 지급한다. 휠은 약 3초 돌다가 `Pin`이 당첨 칸을 가리키며 멈추고, `MessageText`에 결과가 나온다. 하루 횟수를 다 쓰면 더 돌릴 수 없다. 이 태스크에서는 횟수를 메모리에만 들고 있다. 게임을 다시 켜면 처음부터 시작하고, 저장은 태스크 3에서 한다.

- 시계 이동 (`refactor` 커밋으로 분리): `IClock`·`LocalClock`을 `Assets/01_Script/Core/Time/`으로 옮긴다. Unity Editor에서 `.meta`와 함께 옮기고, 출석의 동작은 바뀌지 않는다.
- 4.Domain: `Roulette`에 다음을 더한다.
  - `UsedCount`, `LastSpinDate`
  - `GetRemaining(today)`
  - `CanSpin(today)`: 남은 횟수가 있고 당첨 가능한 칸이 하나 이상
  - `TrySpin(today, roll, out slotIndex, out reward)`
  - 가중치는 합에 대한 비율로 계산한다. 개수나 가중치가 0 이하인 칸은 뽑기에서 뺀다.
- 3.Manager: `RouletteManager`에 다음을 더한다.
  - `CanSpin`
  - `TrySpin(out slotIndex, out reward)`: 오늘 날짜와 `UnityEngine.Random.value`를 넘긴다.
  - `OnRouletteChanged(IReadOnlyRoulette)`
  - 당첨 가능한 칸이 없으면 `Debug.LogWarning`을 남긴다.
- 2.UseCase: `SpinRouletteUseCase`(`CanExecute` / `Execute(out slotIndex)`). 룰렛 기록을 먼저 남기고, 그다음 `CurrencyManager.Add`를 부른다.
- UI: `UI_RoulettePopup`에 다음을 더한다.
  - DOTween으로 `Wheel`을 약 3초 ease-out으로 돌려 당첨 칸 가운데에서 멈춘다.
  - 회전 중에는 `SpinButton`·`CloseButton`을 `interactable = false`로 둔다.
  - 멈추면 `MessageText`에 "젬 N개 획득!"을 적는다.
  - 남은 횟수가 0이면 `SpinButton`을 끄고 `MessageText`에 "내일 다시 돌릴 수 있어요"를 적는다.
  - 창을 열 때 남은 횟수가 있으면 휠을 기본 위치로 둔다. 남은 횟수가 0이면 마지막으로 멈춘 자리에 둔다.
  - 회전 중에 창이 꺼졌다가 다시 열리면 버튼 잠금을 푼다.

### 완료 조건

**EditMode 테스트**

- Given 오늘 한 번도 돌리지 않은 룰렛(하루 횟수 3), When 남은 횟수를 물으면, Then 3이고 돌릴 수 있다.
- Given 오늘 한 번도 돌리지 않은 룰렛, When `TrySpin`하면, Then 성공하고 남은 횟수가 2, `LastSpinDate`가 오늘이 된다.
- Given 오늘 3번 돌린 룰렛, When 다시 `TrySpin`하면, Then 실패하고 보상을 돌려주지 않으며 상태가 바뀌지 않는다.
- Given 확정 보상표(가중치 35·25·18·12·7·3), When `roll`을 경계값으로 넣어 `TrySpin`하면, Then 다음 칸이 뽑히고 그 칸의 보상을 돌려준다.

  | `roll` | 뽑히는 칸 |
  | --- | --- |
  | 0 | 칸 0 (젬 1) |
  | 0.3499 | 칸 0 |
  | 0.35 | 칸 1 |
  | 0.97 | 칸 5 (젬 30) |
  | 0.9999 | 칸 5 |
- Given 가중치를 모두 두 배(합 200)로 한 보상표, When 위와 같은 `roll`로 돌리면, Then 같은 칸이 뽑힌다.
- Given 칸 1의 가중치가 0인 보상표, When `roll`을 0부터 0.99까지 0.01씩 바꿔 돌리면, Then 칸 1은 한 번도 뽑히지 않는다.
- Given 칸 2의 개수가 0인 보상표, When 위와 같이 돌리면, Then 칸 2는 한 번도 뽑히지 않는다.
- Given 모든 칸의 가중치가 0인 보상표, When 돌릴 수 있는지 물으면, Then 돌릴 수 없다. `TrySpin`도 실패하고 횟수가 줄지 않는다.

**Play로 확인**

- Given 남은 횟수 3/3, When `SpinButton`을 누르면, Then 다음이 모두 일어난다.
  - 누르는 즉시 `RemainingText`가 "남은 횟수: 2/3"이 된다.
  - 휠이 빠르게 돌다가 느려지며 약 3초 뒤 멈추고, `Pin`이 칸 가운데를 가리킨다.
  - `MessageText`에 "젬 N개 획득!"이 나온다. N은 `Pin`이 가리킨 칸의 숫자다.
  - HUD의 젬이 N만큼 늘어 있다.
- Given 휠이 도는 중, When `SpinButton`이나 `CloseButton`을 누르면, Then 아무 일도 일어나지 않는다. 멈추면 다시 누를 수 있다.
- Given 3번을 다 돌린 상태, When 창을 보면, Then 다음과 같다. 창을 닫았다 다시 열어도 같다.
  - `RemainingText`는 "남은 횟수: 0/3"이다.
  - `SpinButton`은 회색으로 눌리지 않는다.
  - `MessageText`는 "내일 다시 돌릴 수 있어요"이다.
  - 휠은 마지막으로 멈춘 자리에 있다.
- Given 남은 횟수가 있는 상태에서 한 번 돌린 뒤, When 창을 닫았다 다시 열면, Then `MessageText`가 비어 있고 휠은 기본 위치에 있다.
- Given 보상표의 칸 하나를 골드 500으로 바꾼 상태, When 그 칸이 당첨되면, Then HUD의 골드가 500 늘고 "골드 500개 획득!"이 나온다.
- Given 보상표의 모든 가중치를 0으로 바꾼 상태, When 창을 열면, Then `SpinButton`이 눌리지 않고 Console에 경고가 있다.
- Given 휠이 도는 중, When Play를 멈췄다가 다시 들어오면, Then HUD의 젬에 그 회차 보상이 이미 들어 있다. 재화 저장은 이미 있는 기능이다.
- 출석 창의 동작(열기, 받기, 자동 열기)이 시계 이동 전과 같다.
- 매니저 코드에 `TMPro`·`UnityEngine.UI`·UI 클래스 참조가 없고, Console에 컴파일 오류가 없다.

---

## 태스크 3. 남은 횟수를 계정마다 저장하고 자정에 초기화하기

### 설명

룰렛 기록을 로그인한 이메일마다 `PlayerPrefs`에 저장하고, 게임을 시작할 때 불러온다. 기기 현지 시각 자정이 지나면 남은 횟수가 다시 가득 차고, 안 쓴 횟수는 쌓이지 않는다. 기기 시계가 마지막으로 돌린 날짜보다 과거이면 초기화하지 않는다.

- 4.Domain: `IRouletteRepository`. `Roulette`이 저장된 상태(`UsedCount`, `LastSpinDate`)로 만들어질 수 있게 하고, 날짜 규칙을 마무리한다.
  - 오늘 > `LastSpinDate`이면 쓴 횟수를 0으로 본다.
  - 오늘 < `LastSpinDate`이면 초기화하지 않고, `LastSpinDate`를 과거로 덮어쓰지 않는다.
- 5.Repository: `PlayerPrefsRouletteRepository`
  - `{email}_Roulette_UsedCount`
  - `{email}_Roulette_LastSpinDate`: `yyyy-MM-dd`, InvariantCulture
  - 날짜를 해석할 수 없으면 기록이 없는 것으로 돌려준다.
- 3.Manager: `RouletteManager`
  - `Awake`에서 이메일로 저장소를 만들어 불러온다. 이메일이 없으면 LoginScene으로 보낸다.
  - 쓴 횟수가 0보다 작으면 0으로 보정한다.
  - 돌린 뒤 저장한다.
- 팝업은 열 때마다 남은 횟수를 다시 계산한다. 창을 열어 둔 채 자정이 지나도 실시간으로 갱신하지 않는다.

### 완료 조건

**EditMode 테스트**

- Given 어제 3번 돌린 상태로 만든 룰렛, When 오늘 남은 횟수를 물으면, Then 3이다.
- Given 5일 전에 1번 돌린 상태로 만든 룰렛, When 오늘 남은 횟수를 물으면, Then 3이다. 안 쓴 횟수는 쌓이지 않는다.
- Given 어제 3번 돌린 룰렛, When 오늘 `TrySpin`하면, Then 성공하고 남은 횟수는 2, `LastSpinDate`는 오늘이 된다.
- Given 오늘 2번 돌린 상태로 만든 룰렛, When 오늘 남은 횟수를 물으면, Then 1이다.
- Given `LastSpinDate`가 내일이고 3번 돌린 룰렛(기기 시계가 과거로 감), When 오늘 남은 횟수를 물으면, Then 0이고 돌릴 수 없다.
- Given `LastSpinDate`가 내일이고 1번 돌린 룰렛, When 오늘 `TrySpin`하면, Then 성공하고 남은 횟수는 1이며 `LastSpinDate`는 내일 그대로다.
- Given 하루 횟수 5짜리 보상표와 오늘 3번 돌린 상태, When 남은 횟수를 물으면, Then 2이다. 하루 횟수를 바꿔도 쓴 횟수 기준으로 맞게 계산된다.

**Play로 확인**

- Given 오늘 1번 돌린 상태, When Play를 멈췄다가 다시 로그인해 들어오면, Then 룰렛 창에 "남은 횟수: 2/3"이 보인다.
- Given 계정 A로 3번 다 돌린 상태, When 계정 B로 로그인하면, Then B는 "남은 횟수: 3/3"이다. 다시 A로 로그인하면 0/3 그대로다.
- Given 3번 다 돌리고 `LastSpinDate` 키를 어제로 바꾼 상태, When 게임에 들어와 창을 열면, Then "남은 횟수: 3/3"이고 돌릴 수 있다.
- Given `LastSpinDate` 키를 내일로, `UsedCount`를 3으로 바꾼 상태, When 창을 열면, Then "남은 횟수: 0/3"이고 `SpinButton`이 눌리지 않는다.
- Given `LastSpinDate` 키에 해석할 수 없는 문자열을 넣은 상태, When 게임에 들어오면, Then 오류 없이 "남은 횟수: 3/3"으로 시작한다.
- Given `UsedCount` 키에 -5를 넣은 상태, When 게임에 들어오면, Then 오류 없이 "남은 횟수: 3/3"으로 보인다.
- Given 보상표의 하루 횟수를 5로 바꾸고 오늘 3번 돌린 상태, When 창을 열면, Then "남은 횟수: 2/5"이다.
- Given 로그인 없이 GameScene을 바로 연 상태, When Play를 누르면, Then 경고를 남기고 LoginScene이 열린다.
