# 출석 체크 이슈 분해

- 기준 문서: `prd.md`(구조는 ADR-6), `spec-fixed.md`
- 원칙: 수직 슬라이싱. 이슈 하나만 끝내도 화면에서 보여 줄 수 있는 동작이 있고, 뒤 이슈는 앞 이슈의 결과를 쓴다.
- 완료 조건은 Given-When-Then 형식이다. EditMode 테스트로 확인할 수 없는 것은 「Play로 확인」에 따로 적는다.
- 이미 커밋된 것: `Attendance` 엔티티, `KstCalendar`, `IClock`, `IAttendanceRepository`, 보상 기획 값 타입(`2b0790b`), `PlayerPrefsAttendanceRepository`, `SystemClock`(`0751aaa`), `AttendanceTests` 13개.

| 순서 | 이슈 | 화면에서 보여 줄 동작 | 관련 사용자 스토리 |
| --- | --- | --- | --- |
| 1 | 출석 팝업 열고 닫기와 7일 보상 표시 | HUD 버튼으로 팝업을 열면 7칸에 테이블 보상이 보이고, 닫기 버튼으로 닫힌다 | US-3, US-9 |
| 2 | 오늘 출석 보상 수령과 저장 | 보상 수령을 누르면 재화가 늘고 칸이 체크되며, 다시 켜도 유지된다 | US-5, US-10 |
| 3 | 받을 보상 알림: 자동 팝업과 RedDot | 받지 않은 날 게임에 들어오면 팝업이 자동으로 뜨고 RedDot이 켜진다 | US-1, US-2, US-4 |
| 4 | 7일 기간제 사이클 진행과 초기화 | 다음 날 다음 칸을 받고, 사이클이 끝난 뒤 접속하면 1일차부터 다시 받는다 | US-6, US-7 |
| 5 | 게임 실행 중 날짜 변경 실시간 반영 | 켜 둔 채 KST 자정이 지나면 팝업이 뜨고 새 날의 칸을 받을 수 있다 | US-8 |

---

## 이슈 1. 출석 팝업 열고 닫기와 7일 보상 표시

### 설명

HUD의 `AttendanceButton`으로 `UI_AttendancePopup`을 열고 `CloseButton`으로 닫는다. 팝업의 7칸에는 보상 테이블의 일차·금액·재화 아이콘을 채운다. 이 이슈에서는 수령하지 않고 보여 주기만 한다.

- 보상 테이블 에셋 `Assets/08.Data/AttendanceRewardTable.asset`을 만든다(1~7일차: 젬 10 / 젬 20 / 골드 10,000 / 젬 30 / 젬 40 / 골드 20,000 / 젬 50).
- `AttendanceManager`(`3.Manager`)를 만든다. 이 이슈에서는 테이블을 받아 `Awake`에서 검사하고, `GetReward(int day)`로 보상을 내놓는 데까지만 한다(ADR-9).
- UI 스크립트 `UI_AttendancePopup`, `UI_AttendanceSlot`, `UI_AttendanceButton`(열기만)을 `Assets/02.Scripts/UI/Attendance/`에 만든다.
- `GameScene`에 `AttendanceManager`를 `--- Manager ---` 아래에, 팝업을 `--- UI ---` 아래에 비활성으로 배치한다.

선행 결정:

- ADR-11(팝업 Canvas와 이미 저장된 팝업 인스턴스 처리)을 이 이슈를 시작하기 전에 정한다.
- ADR-9의 TODO(테이블에 골드·젬만 허용할지)를 이 이슈에서 정한다.

### 완료 조건

Play로 확인

- Given `GameScene`에 들어와 팝업이 닫혀 있을 때, When HUD의 `AttendanceButton`을 누르면, Then `UI_AttendancePopup`이 나타난다.
- Given 팝업이 열려 있을 때, When `CloseButton`을 누르면, Then 팝업이 사라진다.
- Given 팝업이 열려 있을 때, Then 1~7칸의 `Day`는 "N일차", `Amount`는 "+금액"(테이블 값)이고, `Coin` 아이콘은 골드 칸이면 골드, 젬 칸이면 젬 아이콘이다. 프리팹에 적혀 있던 100 골드·5 젬은 보이지 않는다.
- Given 1080×2400 세로 화면에서, When 팝업을 열면, Then 팝업이 HUD 위에 그려지고 화면 밖으로 잘리지 않는다.
- Given 보상 테이블이 7줄이 아니거나 금액이 0 이하일 때, When Play를 시작하면, Then `AttendanceManager.Awake`가 예외를 던지고 Console에 이유가 나온다.
- Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

---

## 이슈 2. 오늘 출석 보상 수령과 저장

### 설명

팝업의 `ClaimButton`을 누르면 오늘 칸의 보상을 받고 출석이 확정된다. 출석 상태는 계정별로 저장되어 다시 켜도 유지된다. 이슈 1의 팝업과 매니저를 쓴다.

- `IReadOnlyAttendance`(`4.Domain`)를 추가하고 `Attendance`가 구현한다(ADR-6).
- `AttendanceManager`에 상태를 붙인다. `Awake`에서 로그인 확인 → `PlayerPrefsAttendanceRepository`와 `SystemClock`을 만들고 → 오늘 KST 날짜로 불러온다. `Get()`, `CanClaimToday`, `TryClaim()`, `event Action<IReadOnlyAttendance> OnAttendanceChanged`를 내놓는다.
- `ClaimAttendanceRewardUseCase`(`2.UseCase`)를 만든다. `CanExecute` → `AttendanceManager.TryClaim` → `CurrencyManager.Add(보상)` 순서다.
- 팝업은 `OnAttendanceChanged`를 구독해 칸 상태(`Check`, `Highlight`), `ClaimButton`(`Label`, `interactable`), `MessageText`를 갱신한다. 수령하면 `Confetti`를 잠깐 보여 준다.

### 완료 조건

EditMode 테스트

- Given 오늘 시작한 사이클에서, When 오늘 수령하면, Then 받은 칸 수가 1이 되고 마지막 수령일이 오늘이 된다(기존 테스트로 충족).
- Given 오늘 이미 받았을 때, When 같은 날 다시 수령하면, Then 실패하고 받은 칸 수는 그대로다(기존 테스트로 충족).
- Given 테스트용 이메일의 저장소에 출석 상태를 저장했을 때, When 같은 이메일로 불러오면, Then 사이클 시작일·받은 칸 수·마지막 수령일이 같다.
- Given 다른 이메일로 저장한 상태만 있을 때, When 테스트용 이메일로 불러오면, Then 오늘 시작하는 새 사이클(받은 칸 0)이 나온다.
- Given 저장 값이 깨져 있을 때(날짜 형식이 틀리거나, 받은 칸이 있는데 수령일이 없음), When 불러오면, Then 예외 없이 오늘 시작하는 새 사이클이 나온다.

Play로 확인

- Given 오늘 받지 않은 계정으로 팝업을 열었을 때, Then 다음 칸에 `Highlight`가 켜지고, `ClaimButton`은 누를 수 있고 `Label`은 "보상 수령", `MessageText`는 "오늘 출석 보상을 받으세요."이다.
- Given 받지 않은 1일차 상태에서, When `ClaimButton`을 누르면, Then HUD의 젬이 10 늘고, 1칸에 `Check`가 켜지고, `ClaimButton`은 누를 수 없고 `Label`은 "수령 완료", `MessageText`는 "내일 다시 와 주세요."가 되며, 팝업은 닫히지 않고 `Confetti`가 잠깐 보인다.
- Given 오늘 받은 뒤, When Play를 멈추고 다시 시작해 같은 계정으로 들어오면, Then 받은 칸과 수령 완료 상태가 그대로이고 재화가 다시 더해지지 않는다.
- Given 계정 A가 오늘 받았을 때, When 계정 B로 로그인해 팝업을 열면, Then 계정 B는 받지 않은 상태로 보인다.
- Given 로그인하지 않은 상태로 `GameScene`을 열면, Then 다른 매니저와 같이 `LoginScene`으로 이동한다.
- Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

---

## 이슈 3. 받을 보상 알림: 자동 팝업과 RedDot

### 설명

오늘 받을 보상이 있으면 플레이어가 놓치지 않게 알린다. 이슈 2의 `CanClaimToday`와 `OnAttendanceChanged`를 쓴다.

- `UI_AttendanceButton`이 `Start`에서 `CanClaimToday`이면 팝업을 연다(그날 첫 접속 포함, 수령 전이면 들어올 때마다).
- `UI_AttendanceButton`이 `OnAttendanceChanged`를 구독해 `RedDot`을 켜고 끈다.

### 완료 조건

Play로 확인

- Given 오늘 받지 않은 계정으로, When `GameScene`에 들어오면, Then 팝업이 자동으로 나타나고 `RedDot`이 켜져 있다.
- Given 자동으로 뜬 팝업을 받지 않고 닫았을 때, When Play를 다시 시작해 `GameScene`에 다시 들어오면, Then 팝업이 다시 자동으로 나타난다.
- Given 오늘 이미 받은 계정으로, When `GameScene`에 들어오면, Then 팝업이 자동으로 나타나지 않고 `RedDot`이 꺼져 있다.
- Given `RedDot`이 켜진 상태에서, When 팝업에서 보상을 받으면, Then 팝업을 닫지 않아도 `RedDot`이 바로 꺼진다.
- Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

---

## 이슈 4. 7일 기간제 사이클 진행과 초기화

### 설명

사이클은 시작일 포함 7일 동안 유효하다. 사이클 안에서는 빠진 날이 있어도 다음 칸을 받고, 사이클이 끝난 뒤 처음 접속한 날 새 사이클이 시작된다(ADR-3, `spec-fixed.md` 1장). 이슈 2·3의 수령, 저장, 자동 팝업을 쓴다.

- `AttendanceManager.Awake`에서 불러온 뒤 `TryStartNewCycle(today)`로 끝난 사이클을 오늘 시작하는 새 사이클로 바꾸고, 바뀌었으면 저장한다. 수령하지 않아도 접속하면 시작한다.

### 완료 조건

EditMode 테스트

- Given 1일에 시작한 사이클에서, When 1·3·6일에 받으면, Then 3칸을 받았다(기존 테스트로 충족).
- Given 1일에 시작한 사이클에서, Then 7일까지는 같은 사이클이고 8일에는 끝난 사이클이다(기존 테스트로 충족).
- Given 1·3·6일에 받은 사이클에서, When 10일에 접속하면, Then 10일 시작 사이클이 되고 1일차를 받을 수 있다(기존 테스트로 충족).
- Given 끝난 사이클에서, When 10일에 접속만 하고 12일에 받으면, Then 사이클 시작일은 10일이고 16일까지 이어진다(기존 테스트로 충족).
- Given 1일부터 7일까지 매일 받았을 때, When 8일에 접속하면, Then 받은 칸 0인 새 사이클이 된다(기존 테스트로 충족).

Play로 확인 (OS 날짜를 바꿔 확인한다. 매니저 로직은 `Initialize`에 가짜 시계를 넣어 EditMode로 확인하지만, Play에서는 `Awake`가 `SystemClock`을 만든다)

- Given 오늘 1일차를 받은 계정에서, When OS 날짜를 다음 날로 바꾸고 Play로 들어오면, Then 팝업이 자동으로 뜨고 2칸에 `Highlight`가 켜지며, 받으면 2일차 보상(젬 20)이 더해진다.
- Given 1일차만 받은 계정에서, When OS 날짜를 사이클 시작일로부터 7일 뒤(8일째)로 바꾸고 Play로 들어오면, Then 모든 칸의 `Check`가 꺼지고 1칸에 `Highlight`가 켜진다.
- Given 사이클이 끝난 계정으로 접속만 하고 받지 않았을 때, When Play를 멈추고 같은 날 다시 들어오면, Then 사이클 시작일은 처음 접속한 날 그대로다(PlayerPrefs 값으로 확인).
- Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.

---

## 이슈 5. 게임 실행 중 날짜 변경 실시간 반영

### 설명

게임을 켜 둔 채 KST 자정이 지나거나, 다른 날 앱으로 돌아오면 날짜를 다시 계산해 반영한다(ADR-7). 이슈 3의 자동 팝업과 `RedDot`, 이슈 4의 사이클 처리를 쓴다.

- `AttendanceManager`가 다음 KST 자정까지 기다리는 코루틴(`WaitForSecondsRealtime`)과 앱 복귀(`OnApplicationFocus(true)`, `OnApplicationPause(false)`)에서 오늘 날짜를 다시 계산한다.
- 날짜가 바뀌었을 때만 `TryStartNewCycle` → 저장 → `OnDayChanged` 한 번 → `OnAttendanceChanged`를 내고, 다음 자정 타이머를 다시 건다.
- `UI_AttendanceButton`이 `OnDayChanged`를 구독해 받을 수 있으면 팝업을 연다.
- `ClaimAttendanceRewardUseCase.CanExecute`는 누르는 순간의 시계로 다시 확인한다.

### 완료 조건

EditMode 테스트

- Given UTC 14:30(KST 23:30)일 때, When 다음 KST 자정까지 남은 시간을 구하면, Then 30분이다(기존 테스트로 충족).
- Given UTC 14:59와 15:00일 때, When KST 날짜로 바꾸면, Then 각각 그날과 다음 날이다(기존 테스트로 충족).

Play로 확인

- Given 오늘 받고 팝업을 닫은 채 게임이 켜져 있을 때, When KST 자정이 지나면, Then 팝업이 자동으로 뜨고 `RedDot`이 켜지며 다음 칸을 받을 수 있다.
- Given 오늘 받은 상태에서 다른 앱으로 전환했을 때, When OS 날짜를 다음 날로 바꾸고 게임으로 돌아오면, Then 팝업이 한 번만 뜨고 `OnDayChanged`도 한 번만 나간다(Console 로그로 확인).
- Given 같은 날 안에서, When 다른 앱으로 전환했다가 돌아오면, Then 아무 일도 일어나지 않는다.
- Given 어제 열어 둔 팝업에서 오늘 칸을 이미 받았을 때, When 날짜가 바뀌기 전 화면의 `ClaimButton`을 다시 누르려 해도, Then 보상이 두 번 더해지지 않는다.
- Given 사이클 마지막 날 밤에 게임이 켜져 있을 때, When KST 자정이 지나면, Then 새 사이클이 시작되어 모든 칸의 `Check`가 꺼지고 1칸에 `Highlight`가 켜진다.
- Given 코드를 바꾼 뒤, When Unity가 컴파일하면, Then Console에 컴파일 오류가 없다.
