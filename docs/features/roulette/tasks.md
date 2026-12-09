# 룰렛 태스크 분해

- 기준 문서: `adr.md`, `spec-fixed.md`
- 원칙: 수직 슬라이싱. 태스크 하나만 끝내도 Play에서 볼 수 있는 동작이 있고, 뒤 태스크는 앞 태스크의 결과를 쓴다.
- 완료 조건은 Given-When-Then 형식이며 「EditMode 테스트」와 「Play로 확인」으로 나눈다.

| 순서 | 태스크 | Play에서 보이는 것 |
| --- | --- | --- |
| 1 | 팝업 열고 닫기와 6칸 보상 표시 | HUD 버튼으로 팝업을 열면 6칸에 기획 값 개수·아이콘이 보이고, 닫힌다 |
| 2 | 돌리기: 결과 확정·횟수 차감·저장 | 누르면 바로 재화가 늘고 N/3이 줄며, 다시 켜도 그대로다 |
| 3 | 회전 연출과 표시 보류 | 휠이 약 3초 돌고 멈춘 뒤에 결과 문구·HUD 숫자·남은 횟수·RedDot이 바뀐다 |
| 4 | 하루 초기화와 실시간 날짜 반영 | 다른 날 접속하거나 켜 둔 채 자정이 지나면 3/3으로 돌아오고 RedDot이 켜진다 |

---

## 태스크 1. 팝업 열고 닫기와 6칸 보상 표시

### 설명

HUD의 `UI_RouletteButton`으로 `UI_RoulettePopup`을 열고 `CloseButton`으로 닫는다. 6칸에는 기획 값의 개수와 재화 아이콘을 채운다. 이 태스크에서는 돌리지 않고 보여 주기만 한다.

- `RouletteSlotSpec`, `RouletteTableSO`, 기본값 6칸 상수를 가진 `RouletteDraw`를 `4.Domain`에 만들고, `Assets/08.Data/RouletteTable.asset`을 스펙 2장의 기본값으로 만든다.
- `RouletteManager`(`3.Manager`)는 `Initialize`에서 기획 값을 검사한다. 잘못된 칸은 같은 번호의 기본값으로 바꾸고 `Debug.LogError`를 남긴다(ADR-4). 이 태스크에서 내놓는 것은 `Slots`와 `SpinDurationSeconds`까지다.
- `UI_RoulettePopup`, `UI_RouletteButton`(열기만)을 `UI/Roulette/`에 만든다. 아이콘(`UI_ic_gem`, `UI_ic_gold`)은 팝업의 `[SerializeField]`로 연결한다.
- 씬 배치: 팝업은 HUD의 마지막 자식인 중첩 Canvas로 두고(ADR-10), 매니저는 `--- Manager ---` 아래에 둔다.

### 완료 조건

EditMode 테스트

- Given 기본값 6칸 SO, When `Initialize`, Then `Slots`가 젬 5/10/15/25/50/100, 가중치 35/25/20/12/6/2이고 에러 로그가 없다.
- Given 2번 칸이 "골드 / 개수 0 / 가중치 20", When `Initialize`, Then 2번 칸이 "젬 / 15 / 20"이 되고 에러 로그가 1개 나온다(`LogAssert.Expect`).
- Given 가중치가 0인 칸, 음수인 칸, 개수가 음수인 칸이 있을 때, When `Initialize`, Then 그 칸만 같은 번호의 기본값으로 바뀐다.
- Given 6칸 모두 잘못된 값일 때, When `Initialize`, Then 6칸 모두 기본값이 된다.
- Given 재화가 골드·젬이 아닌 칸이 있을 때, When `Initialize`, Then 그 칸이 기본값으로 바뀐다.
- Given SO의 칸이 4개 또는 8개일 때, When `Initialize`, Then 칸이 6개가 되고(모자라면 기본값으로 채우고 남으면 버림) 에러 로그가 나온다.
- Given 하루 횟수·회전 시간이 0 이하일 때, When `Initialize`, Then 3번·3초로 바뀌고 에러 로그가 나온다.

Play로 확인

- Given 게임 화면에서 팝업이 닫혀 있을 때, When `UI_RouletteButton`을 누르면, Then 팝업이 HUD 위에 그려지고 1080×2400 세로 화면 밖으로 잘리지 않는다.
- Given 팝업이 열려 있을 때, Then `Amount0~5`는 5/10/15/25/50/100이다. 프리팹 값(1, 2, 3, 5, 10, 30)은 보이지 않고, `GemIcon0~5`는 젬 아이콘이다.
- Given SO의 한 칸을 골드로 바꿨을 때, When 팝업을 열면, Then 그 칸의 아이콘이 골드다.
- Given 팝업이 열려 있을 때, When `CloseButton`을 누르면, Then 팝업이 닫힌다.
- Given 접속했을 때, Then 팝업이 저절로 열리지 않는다.
- Given 코드를 바꾼 뒤, Then Console에 컴파일 오류가 없다.

---

## 태스크 2. 돌리기: 결과 확정·횟수 차감·저장

### 설명

`SpinButton`을 누르면 결과 칸을 뽑고, 횟수를 줄이고, 보상을 지급하고, 저장한다. 회전 연출은 아직 없으므로 누르는 즉시 `RemainingText`·`MessageText`·HUD 숫자·`RedDot`이 바뀐다. 연출 뒤로 미루는 일은 태스크 3에서 한다.

- 먼저 할 일: `IClock`·`SystemClock`·`KstCalendar`를 `Core/Time/`으로 옮기는 `refactor:` 커밋을 따로 한다(ADR-7). 이동은 Unity Editor에서 하고, 출석 테스트가 계속 통과하는지 확인한다.
- `Roulette`·`IReadOnlyRoulette`·`RouletteSpinResult`·`IRouletteRepository`를 만든다. 이 태스크에서 엔티티는 "오늘 기록이면 저장된 남은 횟수"까지만 다룬다.
- 뽑기는 `RouletteDraw.Pick(weights, roll)`로 하고, `Random.Range(0, 합)`은 매니저가 부른다(ADR-6).
- `PlayerPrefsRouletteRepository`는 `{이메일}_Roulette_RemainingSpins`와 `{이메일}_Roulette_LastSpinDate` 두 키를 쓴다. 기록이 깨졌으면 "기록 없음"으로 돌려준다(ADR-9).
- `RouletteManager`에 로그인 확인, `Get()`, `RemainingToday`, `CanSpinToday`, `TrySpin(out result)`, `OnRouletteChanged`를 더하고, `SpinRouletteUseCase`를 만든다.
- 팝업은 `RemainingText`("남은 횟수: N/3"), `SpinButton` 회색 처리, `MessageText`(결과 문구 / "내일 다시 돌릴 수 있어요")를 그린다. 버튼은 `RedDot`을 켜고 끈다.

### 완료 조건

EditMode 테스트

- `RouletteDraw.Pick`: 가중치 기본값에서 roll 0·34 → 0번 칸, 35 → 1번, 59 → 1번, 60 → 2번, 98·99 → 5번. 합이 100이 아닌 가중치(예: 1/1/1/1/1/1)에서도 누적 규칙대로 뽑는다.
- `Roulette`: 오늘 기록이 없으면 3을 돌려주고 `CanSpin`이 참이다. `TryUseSpin`을 3번 하면 0이 되고, 4번째는 거짓이며 값이 바뀌지 않는다.
- `PlayerPrefsRouletteRepository`: 저장한 뒤 불러오면 같은 값이다. 계정 A와 B는 따로 저장된다. 남은 횟수가 −1이나 4이거나 날짜를 읽을 수 없으면 "기록 없음"을 돌려준다.
- `RouletteManager`: `TrySpin`이 성공하면 남은 횟수가 1 줄고, 저장되고, `OnRouletteChanged`가 한 번 나간다. 결과 칸 번호는 0~5다. 0/3이면 `TrySpin`이 거짓이고 저장하지 않는다. 로그인하지 않았으면 시작을 막는다.
- `SpinRouletteUseCase`: 성공하면 `CurrencyManager`에 결과 칸의 보상이 더해진다. 0/3이면 재화가 바뀌지 않는다.

Play로 확인

- Given 처음 하는 계정으로 팝업을 열면, Then "남은 횟수: 3/3", `MessageText`는 비어 있고 `RedDot`이 켜져 있다.
- Given 3/3일 때, When `SpinButton`을 누르면, Then 젬이 결과 칸 개수만큼 늘고, "남은 횟수: 2/3"과 "+N 젬 획득!"이 보인다.
- Given 3번 다 썼을 때, Then 0/3, `SpinButton` 회색, `RedDot`이 꺼진다. 팝업을 다시 열면 "내일 다시 돌릴 수 있어요"가 보인다.
- Given 1번 돌리고 Play를 껐다 켰을 때, Then 2/3이고 젬도 늘어 있다.
- Given A 계정으로 3번 다 썼을 때, When B 계정으로 로그인하면, Then B는 3/3이다.
- Given 로그인하지 않고 게임 화면으로 들어오면, Then 로그인 화면으로 보낸다.

---

## 태스크 3. 회전 연출과 표시 보류

### 설명

누르는 순간 기록은 끝나고, `Wheel`이 약 3초 돌다가 결과 칸 가운데에 멈춘다. 화면은 회전이 멈춘 뒤에 바뀐다. 태스크 2에서 즉시 바뀌던 표시를 회전이 멈춘 뒤로 미룬다.

- 팝업에 DOTween 회전(감속)을 넣는다. 0번 칸 각도와 회전 방향은 `[SerializeField]`로 둔다. 팝업을 열 때 `Wheel`을 처음 각도로 되돌린다(ADR-2).
- 회전하는 동안 `SpinButton`과 `CloseButton`의 `interactable`을 끈다.
- `UI_Currency`에 `Hold(Currency)`·`Release(Currency)`를 더한다. 팝업은 누를 때 보류하고, 회전이 끝날 때와 `OnDestroy`에서 푼다(ADR-3, 기존 파일 수정).
- 팝업은 `IsSpinning`·`OnSpinFinished`를 내놓는다. 회전 중에는 팝업과 버튼이 `OnRouletteChanged`를 화면에 반영하지 않고, 회전이 끝나면 매니저의 지금 상태로 한 번 다시 그린다(ADR-5).
- 백그라운드에서 돌아왔을 때 `Time.realtimeSinceStartup` 기준으로 회전 시간이 지났으면 Tween을 `Complete()`한다.

### 완료 조건

EditMode 테스트

- `UI_Currency`의 보류 계산: 잔액 1000, 젬 50 보류 → 표시 950. 보류한 뒤 다른 이유로 잔액이 +30 → 표시 980. `Release` → 표시 1080. (EditMode로 테스트하기 어렵다고 결정하면 이 항목은 Play 확인으로 옮긴다.)
- `RouletteManager`의 `SpinDurationSeconds`가 SO 값을 따르고, 0 이하이면 3이다(태스크 1 테스트로 이미 확인했으면 생략).

Play로 확인

- Given 3/3일 때, When `SpinButton`을 누르면, Then `Wheel`이 약 3초(SO 값) 돌다가 천천히 멈추고, `Pin`이 결과 칸 가운데를 가리킨다.
- Given 회전 중일 때, Then `RemainingText`·`MessageText`·HUD 젬 숫자·`RedDot`이 누르기 전 값 그대로다. 오리 자동 공격으로 골드는 계속 늘어난다.
- Given 회전 중일 때, When `SpinButton`을 연타하거나 `CloseButton`을 누르면, Then 아무 일도 일어나지 않는다(한 번만 돌아간다).
- Given 회전이 멈추면, Then 결과 문구, HUD 젬 증가, N/3 감소가 그때 보인다.
- Given 마지막 횟수로 돌렸을 때, Then 멈춘 뒤 결과 문구가 먼저 보이고 `RedDot`이 그때 꺼진다. 팝업을 다시 열면 0/3 안내 문구가 보인다.
- Given 팝업을 다시 열면, Then `Wheel`이 처음 각도에서 시작한다.
- Given 회전 중 백그라운드로 보냈다가 3초가 넘어 돌아오면, Then 결과 칸에 멈춘 상태로 결과가 보인다. 3초 안에 돌아오면 회전이 이어진다.
- Given 회전 중 Play를 끄고 다시 켜면, Then 재화와 횟수는 반영되어 있고 결과 문구는 보이지 않는다.

---

## 태스크 4. 하루 초기화와 실시간 날짜 반영

### 설명

KST 날짜가 바뀌면 3/3으로 돌아온다. 다른 날 접속, 미래 날짜, 켜 둔 채 자정, 앱 복귀를 모두 다룬다.

- 엔티티 규칙: 마지막으로 돌린 날짜가 오늘이면 저장된 남은 횟수를, 아니면 하루 횟수를 돌려준다(ADR-8).
- 매니저에 `RefreshDate()`와 `OnDayChanged`를 더한다. 날짜가 바뀌었을 때만 `OnDayChanged`와 `OnRouletteChanged`를 한 번씩 낸다.
- 출석 ADR-7처럼 자정 코루틴과 앱 복귀 콜백(`OnApplicationFocus`/`Pause`)에서 `RefreshDate()`를 부른다.
- 회전 중 자정이 지나면 태스크 3의 ADR-5 규칙에 따라 회전이 끝난 뒤 3/3으로 다시 그려지는지 확인한다.

### 완료 조건

EditMode 테스트(가짜 `IClock`)

- Given 어제 0/3 기록, When 오늘 불러오면, Then 3/3이고 `CanSpin`이 참이다.
- Given 어제 1번만 돌린 기록(2/3), When 오늘 불러오면, Then 3/3이다(남은 횟수가 넘어오지 않는다).
- Given 마지막으로 돌린 날짜가 내일(미래), When 오늘 불러오면, Then 오류 없이 3/3이다.
- Given 오늘 23:59 KST에 1/3, When 시계를 00:00 KST로 옮기고 `RefreshDate()`, Then 3/3이고 `OnDayChanged`·`OnRouletteChanged`가 한 번씩 나간다.
- Given 날짜가 그대로일 때, When `RefreshDate()`를 두 번 부르면, Then 이벤트가 나가지 않는다.
- Given 날짜가 바뀐 뒤, When `RefreshDate()`를 연달아 두 번 부르면(포커스·일시정지 둘 다), Then 이벤트는 한 번만 나간다.
- Given UTC 15:00(KST 자정)을 기준으로, Then 기기 시간대와 상관없이 KST 날짜로 판정한다.

Play로 확인(OS 날짜·시간을 바꿔 확인)

- Given 0/3으로 종료한 뒤 OS 날짜를 다음 날로 바꾸고 켜면, Then 3/3이고 `RedDot`이 켜져 있다.
- Given 팝업을 연 채 KST 자정을 넘기면, Then 그 자리에서 3/3이 되고 `SpinButton`을 누를 수 있고 `RedDot`이 켜진다.
- Given 회전 중 자정이 지나면, Then 이번 회전을 끝까지 보여 주고 결과 문구가 나온 뒤 3/3으로 바뀌고 `RedDot`이 켜진다.
- Given 앱을 백그라운드로 보낸 채 날짜가 바뀌고 돌아오면, Then 3/3이 된다.
- Given OS 시계를 과거로 되돌리면(저장된 날짜가 미래), Then 오류 없이 3/3이다.

---

## 나눌 때 정한 것

- ADR-7 시계 이동은 화면에서 볼 수 있는 동작이 없으므로 태스크로 따로 두지 않고, 태스크 2를 시작하기 전에 하는 `refactor:` 커밋으로 넣었다.
- 태스크 2는 회전 없이도 "누르면 재화와 횟수가 바뀌고 저장된다"를 Play에서 확인하려고 표시를 바로 바꾼다. 연출에 맞춘 시점은 태스크 3에서 바로잡는다.
- `UI_Currency`가 MonoBehaviour라서 보류 계산을 EditMode로 테스트하기 어려울 수 있다. 태스크 3의 `/test-scenarios` 단계에서 Play 확인으로 옮길지 정한다.
