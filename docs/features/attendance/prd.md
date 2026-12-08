# 출석 체크 PRD

- 기준 문서: `spec-fixed.md`(정리 명세), `spec-original.md`(원본 기능 정의서)
- 상태: 초안(뼈대)

---

## 1. 개요

### 배경

플레이어가 매일 게임에 돌아올 이유를 만든다. 하루에 한 번 출석하면 골드나 젬 보상을 받고, 7일이 한 사이클이다.

### 목표

- 하루(KST 기준)에 한 번, 출석 보상을 받을 수 있다.
- 사이클 시작일부터 7일 동안 빠진 날이 있어도 진행도가 이어진다(누적 방식).
- 오늘 받을 보상이 있으면 플레이어가 놓치지 않도록 팝업과 HUD `RedDot`으로 알린다.
- 출석 상태는 계정별로 저장되어 다시 접속해도 유지된다.

### 핵심 규칙 요약

| 항목 | 규칙 |
| --- | --- |
| 날짜 경계 | KST(UTC+9) 자정 |
| 사이클 | 시작일 포함 7일 동안 유효, 기간이 지나면 받은 칸 수와 상관없이 초기화 |
| 사이클 시작 | 사이클이 없거나 끝난 뒤 처음 접속한 날(수령하지 않아도 시작) |
| 출석 확정 | `ClaimButton`을 눌러 보상을 받아야 확정 |
| 자동 팝업 | 오늘 받지 않았으면 `GameScene`에 들어올 때마다, 그리고 켜 둔 채 날짜가 바뀌면 |
| 보상 | 1~7일차: 젬 10 / 젬 20 / 골드 10,000 / 젬 30 / 젬 40 / 골드 20,000 / 젬 50 |

### 성공 기준

- TODO

---

## 2. 사용자 스토리

| ID | 사용자 스토리 | 인수 조건 |
| --- | --- | --- |
| US-1 | 플레이어로서, 오늘 처음 게임에 들어오면 출석 창이 자동으로 떠서 보상을 놓치지 않고 싶다. | 오늘 받지 않았으면 `GameScene` 진입 시 `UI_AttendancePopup`이 나타난다. |
| US-2 | 플레이어로서, 출석 창을 닫았다가 다시 들어와도 아직 받지 않았다면 다시 안내받고 싶다. | 같은 날이라도 수령 전이면 `GameScene`에 들어올 때마다 팝업이 나타난다. |
| US-3 | 플레이어로서, 원할 때 HUD 버튼으로 출석 창을 열고 닫고 싶다. | `AttendanceButton`을 누르면 팝업이 나타나고, `CloseButton`을 누르면 사라진다. |
| US-4 | 플레이어로서, 오늘 받을 보상이 남았는지 HUD에서 바로 알고 싶다. | 받을 수 있으면 `RedDot`이 켜지고, 수령하면 꺼진다. |
| US-5 | 플레이어로서, 보상 수령 버튼을 눌러 오늘의 출석 보상을 받고 싶다. | `ClaimButton`을 누르면 다음 칸의 보상이 재화에 더해지고, 그 칸이 체크로 바뀐다. 하루에 한 번만 받을 수 있다. |
| US-6 | 플레이어로서, 며칠 빠지더라도 사이클 안이라면 진행도가 이어지길 원한다. | 사이클(시작일 포함 7일) 안에서는 빠진 날이 있어도 받은 칸의 다음 칸을 받는다. |
| US-7 | 플레이어로서, 7일이 지나면 새 사이클이 시작되어 다시 1일차부터 받고 싶다. | 사이클이 끝난 뒤 처음 접속한 날 새 사이클이 시작되고 1일차를 받을 수 있다. |
| US-8 | 플레이어로서, 게임을 켜 둔 채 자정이 지나면 새 날의 출석을 바로 받고 싶다. | KST 자정이 지나거나 다른 날 앱으로 돌아오면 상태를 다시 계산하고, 받을 수 있으면 팝업이 나타난다. |
| US-9 | 플레이어로서, 각 칸에 어떤 보상이 있는지 미리 보고 싶다. | 7칸에 일차, 보상 금액, 재화 아이콘(골드·젬)이 표시된다. |
| US-10 | 플레이어로서, 다른 계정으로 로그인해도 계정별 출석 상태가 따로 유지되길 원한다. | 출석 상태는 계정(이메일)별로 저장되고 불러온다. |

---

## 3. 기술 결정

ADR 형식으로 기록한다. 각 항목은 Context / Decision / Alternatives / Consequences로 채운다.

전체 구조는 ADR-6에서 정했다. ADR-1, 3, 4, 5, 8은 질의응답에서 정한 출석 규칙이고 ADR-6의 구조 선택으로 정해지는 결정이 아니므로, 결정 내용은 `spec-fixed.md`를 따르고 ADR 본문은 아직 비워 둔다.

### ADR-1. 날짜 경계를 KST 자정으로 고정

- **Context**: TODO — 질의응답에서 정한 규칙이며 ADR-6의 구조 선택으로 정해지지 않는다. 결정 내용은 `spec-fixed.md` 1장 "날짜 기준"에 있고, 근거 정리는 따로 작성한다.
- **Decision**: TODO — 위와 같음
- **Alternatives**: TODO — 위와 같음
- **Consequences**: TODO — 위와 같음

### ADR-2. 시계를 `IClock`으로 분리

- **Context**: 출석 규칙은 모두 "오늘 KST 날짜"를 기준으로 판정한다. 엔티티가 `DateTime.UtcNow`를 직접 읽으면 EditMode 테스트에서 날짜를 정할 수 없고, 나중에 서버 시간으로 바꿀 때 고칠 곳이 흩어진다. ADR-6에서 업그레이드와 같은 모양(엔티티·매니저·저장소)을 골랐으므로 시계도 그 계층 규칙 안에 자리를 정해야 한다.
- **Decision**:
  - `IClock`(`DateTime UtcNow`)은 `4.Domain`에, 기기 시계 구현 `SystemClock`은 `5.Repository`에 둔다.
  - `AttendanceManager.Awake`가 저장소처럼 `SystemClock`을 직접 `new`로 만들어 `Initialize(AttendanceRewards rewards, IAttendanceRepository repository, IClock clock)`에 넘기고, 필드 타입은 `IClock`으로 둔다(outgame 규칙의 저장소 예외와 같은 방식). 테스트는 `Initialize`에 가짜 시계를 넘긴다(이슈 2에서 더함, 2026-12-08).
  - UTC → KST 날짜 변환과 다음 자정까지 남은 시간은 `KstCalendar`(`4.Domain`, 정적 클래스)가 계산한다. KST는 일광 절약 시간이 없으므로 고정 +9시간으로 계산한다.
  - `Attendance` 엔티티는 시계를 모르고, 매니저가 계산한 `today`(KST 날짜)를 매개변수로 받는다.
- **Alternatives**:
  - 매니저·엔티티에서 `DateTime.UtcNow`를 직접 읽기: 코드는 짧지만 테스트에서 날짜를 고정할 수 없어 고르지 않았다.
  - `TimeZoneInfo`로 한국 시간대 찾기: 플랫폼마다 시간대 ID가 달라(Windows `Korea Standard Time`, 그 밖 `Asia/Seoul`) 실패할 수 있고, 고정 오프셋으로 충분해 고르지 않았다.
- **Consequences**:
  - 좋은 점: 엔티티와 `KstCalendar`는 임의의 날짜로 EditMode 테스트를 할 수 있다(13개 테스트 통과). 서버 시계로 바꿀 때 `IClock` 구현 하나만 교체하면 날짜 기준이 바뀐다.
  - 좋은 점: 매니저도 `Initialize`에 가짜 시계·가짜 저장소를 넘겨 EditMode 테스트를 할 수 있다(`AttendanceManagerTests`, `ClaimAttendanceRewardUseCaseTests`).
  - 단점: `Awake`가 만드는 실제 시계(`SystemClock`)와 로그인 확인 경로는 EditMode에서 부를 수 없어 Play로 확인한다.
  - 단점: `SystemClock`은 저장소가 아닌데 `5.Repository`에 있다. "바깥 세계에 닿는 구현"이라는 뜻으로 넓혀 둔 자리다.

### ADR-3. 7일 기간제 사이클과 접속일 기준 사이클 시작

- **Context**: TODO — 질의응답에서 정한 규칙이며 ADR-6의 구조 선택으로 정해지지 않는다. 결정 내용은 `spec-fixed.md` 1장 "7일 기간제 사이클"에 있고, 근거 정리는 따로 작성한다.
- **Decision**: TODO — 위와 같음
- **Alternatives**: TODO — 위와 같음
- **Consequences**: TODO — 위와 같음

### ADR-4. 수령 버튼으로 출석 확정

- **Context**: TODO — 질의응답에서 정한 규칙이며 ADR-6의 구조 선택으로 정해지지 않는다. 결정 내용은 `spec-fixed.md` 1장 "출석 확정"에 있고, 근거 정리는 따로 작성한다. 수령을 유스케이스로 만드는 방식은 ADR-6에 적었다.
- **Decision**: TODO — 위와 같음
- **Alternatives**: TODO — 위와 같음
- **Consequences**: TODO — 위와 같음

### ADR-5. 자동 팝업 표시 조건(수령 전이면 진입할 때마다)

- **Context**: TODO — 질의응답에서 정한 규칙이며 ADR-6의 구조 선택으로 정해지지 않는다. 결정 내용은 `spec-fixed.md` 4장 "팝업 열기·닫기"에 있고, 근거 정리는 따로 작성한다.
- **Decision**: TODO — 위와 같음
- **Alternatives**: TODO — 위와 같음
- **Consequences**: TODO — 위와 같음

### ADR-6. 전체 구조: 파일, 폴더, 이름 구성

- **Context**:
  - 출석은 저장되는 게임 상태라 아웃게임 구조(`.claude/rules/outgame.md`)를 따라야 한다.
  - 팀은 업그레이드를 엔티티(`Upgrade`), 읽기 전용 인터페이스(`IReadOnlyUpgrade`), 매니저(`UpgradeManager`), 유스케이스(`PurchaseUpgradeUseCase`)로 만들어 봤다. 받은 코드를 읽고 검수하려면 같은 모양이어야 한다.
  - 세 가지 구조를 비교했다. A. 엔티티 중심(업그레이드 모양), B. 불변 스냅샷과 순수 규칙 함수, C. 출석 서비스 인터페이스(계정의 `IAuthService` 모양).
- **Decision**: A안. 업그레이드와 같은 모양으로 만든다.

  | 계층 | 위치 | 파일(타입) | 하는 일 |
  | --- | --- | --- | --- |
  | 4.Domain | `Assets/02.Scripts/Outgame/Attendance/4.Domain/` | `Attendance` | 엔티티. 사이클 시작일·받은 칸 수·마지막 수령일을 들고, `CanClaim`·`IsCycleOver`·`HasClaimedOn`으로 판정하며, `TryClaim`·`TryStartNewCycle`로만 상태를 바꾼다 |
  | | | `IReadOnlyAttendance` | 엔티티를 바깥(UI·유스케이스)에 내보내는 읽기 전용 인터페이스(`IReadOnlyUpgrade`와 같은 역할) |
  | | | `KstCalendar`, `IClock` | 날짜 계산과 시계(ADR-2) |
  | | | `IAttendanceRepository` | 저장소 인터페이스(ADR-10) |
  | | | `AttendanceRewardSpec`, `AttendanceRewardTableSO` | 보상 기획 값(ADR-9) |
  | 5.Repository | `Outgame/Attendance/5.Repository/` | `PlayerPrefsAttendanceRepository`, `SystemClock` | 저장소와 시계 구현 |
  | 3.Manager | `Outgame/Attendance/3.Manager/` | `AttendanceManager` | `SingletonBehaviour<AttendanceManager>`. 엔티티를 유일하게 들고, `Awake`에서 테이블 검증·로그인 확인 뒤 저장소·시계를 만들어 `Initialize`로 불러오기를 하고, 상태를 바꾼 뒤 저장하고 알린다 |
  | 2.UseCase | `Outgame/Attendance/2.UseCase/` | `ClaimAttendanceRewardUseCase` | `CanExecute`로 오늘 받을 수 있는지 확인 → `AttendanceManager.TryClaim` → 성공하면 `CurrencyManager.Add(보상)`. 앞 단계가 실패하면 다음 단계를 부르지 않는다 |
  | 1.Presentation | `Assets/02.Scripts/UI/Attendance/` | `UI_AttendancePopup`, `UI_AttendanceSlot`, `UI_AttendanceButton` | 팝업 전체, 칸 하나, HUD 버튼(`RedDot`·팝업 열기·자동 팝업) |
  | 기획 값 | `Assets/08.Data/` | `AttendanceRewardTable.asset` | 7일 보상 테이블 |
  | 테스트 | `Assets/02.Scripts/Tests/Editor/` | `AttendanceTests` | 엔티티와 `KstCalendar` EditMode 테스트 |
  | | | `AttendanceManagerTests`, `ClaimAttendanceRewardUseCaseTests`, `PlayerPrefsAttendanceRepositoryTests` | 매니저(`Initialize`·`TryClaim`·`RefreshDate`), 유스케이스, 저장소 EditMode 테스트 |
  | | | `AttendanceTestDoubles` | 가짜 시계 `FakeClock`, 가짜 저장소 `FakeAttendanceRepository` |

  - 매니저가 내는 이벤트: `event Action<IReadOnlyAttendance> OnAttendanceChanged`(수령, 사이클 시작 등 상태가 바뀌면. `OnUpgradeChanged`와 같은 모양), `event Action OnDayChanged`(실행 중 KST 날짜가 바뀌면, ADR-7).
  - 매니저가 내놓는 읽기: `IReadOnlyAttendance Get()`, `bool CanClaimToday`, `Currency GetReward(int day)`. 바꾸는 메서드는 수령 `bool TryClaim()`과 날짜 재계산 `bool RefreshDate()`(ADR-7)이고, `void Initialize(...)`는 `Awake`와 테스트가 부르는 초기화다.
  - 매니저끼리는 부르지 않는다. 출석과 재화를 함께 바꾸는 일은 유스케이스만 한다.
  - 이미 커밋된 `2b0790b`(도메인·테스트)와 `0751aaa`(저장소·시계)는 이 구조에 맞으므로 그대로 쓴다. `IReadOnlyAttendance`는 아직 없으므로 추가한다.
- **Alternatives**:
  - B. 불변 스냅샷(`readonly struct AttendanceState`)과 순수 규칙 함수, JSON 한 키 저장: 순수 함수라 테스트 준비가 가장 적고 반쪽 저장이 없다는 장점이 있다. 하지만 업그레이드와 모양이 달라 검수할 때 새로 익혀야 하고, JSON 저장과 규칙 함수 클래스는 코드베이스에 처음 나오는 형태다. 이미 커밋된 도메인과 저장소도 다시 써야 해서 고르지 않았다.
  - C. 출석 서비스 인터페이스(`IAttendanceService`, `LocalAttendanceService`): 서버로 바꿀 때 구현 하나만 교체하면 된다는 장점이 있다. 하지만 판정과 저장이 5계층 서비스에 섞여 outgame 규칙("상태는 매니저만 든다", "규칙은 4.Domain", "저장소는 저장만")과 어긋난다. 서버가 날짜를 판정하게 바꿀 때는 어느 안이든 수령 유스케이스를 서버 응답을 기다리게 바꿔야 하므로, 서버 전환의 쉬움은 이번 선택의 기준으로 삼지 않았다.
- **Consequences**:
  - 좋은 점: 업그레이드와 같은 모양이라 파일 위치와 이름만 보고도 역할을 알 수 있고, 같은 관점으로 검수할 수 있다.
  - 좋은 점: 출석 규칙이 엔티티 하나에 모여 EditMode 테스트로 날짜별 경우를 모두 확인할 수 있다.
  - 좋은 점: 이미 커밋된 도메인·저장소·테스트를 그대로 쓴다.
  - 단점: 매니저의 상태 처리(`Initialize`, `TryClaim`, `RefreshDate`)는 `Initialize` 주입으로 EditMode 테스트를 하지만, Unity 콜백에 묶인 동작(자정 타이머 코루틴, `OnApplicationFocus`·`OnApplicationPause` 연결, `Awake`의 로그인 확인)과 UI(자동 팝업, `RedDot`)는 Play로 확인한다.
  - 단점: 엔티티가 바뀌는 객체라 매니저가 바꿀 때마다 저장을 직접 불러야 한다. 저장을 빠뜨리면 상태와 저장 값이 어긋난다.
  - 단점: 수령 기록과 재화 지급이 한 묶음(트랜잭션)이 아니다. 출석은 저장됐는데 재화 지급 중 예외가 나면 보상을 잃는다(업그레이드 구매의 "재화 차감 후 레벨업"과 같은 한계).
  - 단점: outgame 규칙의 "엔티티는 식별자로 같음을 비교한다"를 따르지 않는다. 출석은 계정당 하나라 식별자가 없기 때문이다.
  - 단점: `spec-fixed.md` 5장 설계 표에는 `IReadOnlyAttendance`가 없다. 이 PRD가 우선한다.

### ADR-7. 게임 실행 중 날짜 변경 실시간 반영

- **Context**: 실시간 반영은 질의응답에서 정했다(`spec-fixed.md` 4장). ADR-6에서 상태를 매니저가 들고 이벤트로 알리는 구조를 골랐으므로, 날짜가 바뀐 것을 누가 감지하고 어떻게 알릴지를 그 구조 안에서 정해야 한다. 모바일에서는 앱 복귀 때 `OnApplicationFocus`와 `OnApplicationPause`가 함께 불릴 수 있다.
- **Decision**:
  - `AttendanceManager`가 감지한다. `KstCalendar.UntilNextMidnight`만큼 기다리는 코루틴(`WaitForSecondsRealtime`)과 앱 복귀(`OnApplicationFocus(true)`, `OnApplicationPause(false)`) 때 오늘 KST 날짜를 다시 계산한다.
  - 날짜 재계산은 `bool RefreshDate()` 하나에 모은다. 들고 있던 날짜와 같으면 아무것도 하지 않고 `false`다. 다르면 날짜를 바꾸고, `TryStartNewCycle`이 `true`일 때만 저장한 뒤 `OnDayChanged`를 한 번 내고, `OnAttendanceChanged`도 내고 `true`를 돌려준다. `true`면 다음 자정 타이머를 다시 건다. 날짜 비교로 막으므로 앱 복귀 때 두 콜백이 모두 불려도 이벤트는 한 번만 나간다.
  - `UI_AttendanceButton`이 `OnDayChanged`를 구독해 받을 수 있으면 팝업을 연다. `RedDot`은 `OnAttendanceChanged`로 갱신한다.
  - `RefreshDate`는 가짜 시계로 EditMode 테스트를 한다(이슈 5). 자정 타이머 코루틴, 앱 복귀 콜백 연결, 자동 팝업은 Play로 확인한다.
- **Alternatives**:
  - `Update`에서 매 프레임 또는 1초마다 날짜 확인: 구현은 단순하지만 대부분의 프레임이 헛일이고, UI를 매 프레임 갱신하지 않는다는 규칙의 취지와 어긋나 고르지 않았다.
  - 씬에 들어올 때만 반영: 질의응답에서 실시간 반영을 골라 제외했다.
- **Consequences**:
  - 좋은 점: 날짜 변경 처리가 매니저 한 곳에 모이고, UI는 이벤트만 구독한다.
  - 좋은 점: 날짜 비교 한 줄로 중복 이벤트를 막는다.
  - 좋은 점: 날짜가 바뀌는 경우(자정 직전·직후, 며칠 건너뜀, 사이클 끝, 연속 호출)를 `RefreshDate` EditMode 테스트로 확인한다.
  - 단점: 타이머와 앱 복귀 연결은 Play에서 확인해야 하고, 실제 자정을 기다리거나 OS 시계를 바꿔야 한다. Play에서는 `Awake`가 `SystemClock`을 만들어 가짜 시계를 넣을 수 없기 때문이다(ADR-2).
  - 단점: 기기가 잠들면 코루틴 타이머가 멈출 수 있다. 앱 복귀 확인으로 메우지만, 복귀 콜백이 오지 않는 환경(예: 에디터에서 포커스만 잃는 경우)에서는 늦게 반영될 수 있다.

### ADR-8. 시계 조작에 대응하지 않음

- **Context**: TODO — 질의응답에서 정한 규칙이며 ADR-6의 구조 선택으로 정해지지 않는다. 결정 내용은 `spec-fixed.md` 1장 "시계 조작"에 있고, 근거 정리는 따로 작성한다.
- **Decision**: TODO — 위와 같음
- **Alternatives**: TODO — 위와 같음
- **Consequences**: TODO — 위와 같음

### ADR-9. 보상 값을 기획 테이블 SO로 관리

- **Context**: 보상 값은 질의응답에서 기획 테이블로 두기로 정했다. ADR-6에서 업그레이드와 같은 모양을 골랐으므로 테이블도 `UpgradeSpec`·`UpgradeSpecTableSO`와 같은 모양이어야 한다. 프리팹 글자에는 예전 값(100 골드, 5 젬)이 적혀 있다.
- **Decision**:
  - `AttendanceRewardSpec`(`[Serializable]`, `CurrencyType`, `double Amount`)과 그 목록을 담는 `AttendanceRewardTableSO`를 `4.Domain`에 두고, 에셋은 `Assets/08.Data/AttendanceRewardTable.asset`에 둔다.
  - `AttendanceManager`가 `[SerializeField]`로 테이블을 받고, `Awake`에서 정확히 `Attendance.CycleDays`(7)줄인지, 금액이 0보다 큰지 검사해 아니면 예외를 던진다(`UpgradeManager`의 테이블 검사와 같은 방식).
  - 보상은 `GetReward(day)`로 `Currency` 값 객체를 돌려줘 유스케이스가 `CurrencyManager.Add`에 바로 넘긴다.
  - 재화 아이콘 스프라이트는 화면의 일이므로 테이블이 아니라 `UI_AttendancePopup`의 `[SerializeField]`로 연결한다.
- **Alternatives**:
  - 코드 상수 배열: 값을 바꿀 때마다 코드를 고쳐야 하고 업그레이드 방식과 달라 고르지 않았다.
  - 프리팹 글자를 그대로 쓰고 지급 값만 따로 두기: 화면 값과 지급 값이 어긋날 수 있어 고르지 않았다.
  - 테이블 줄에 아이콘 스프라이트 넣기: 도메인 기획 값에 화면 자원이 섞여 고르지 않았다.
- **Consequences**:
  - 좋은 점: 기획자가 Inspector에서 값을 바꾸고, 화면과 지급이 같은 값을 쓴다.
  - 좋은 점: 잘못된 테이블은 게임 시작 때 바로 드러난다.
  - 단점: 사이클 길이(7)는 코드 상수라 칸 수를 바꾸려면 코드·테이블·프리팹을 함께 고쳐야 한다.
  - 단점: `CurrencyType`에 `Ruby`도 있어 테이블에 넣을 수 있지만 UI에는 골드·젬 아이콘만 있다. 테이블 검사에서 골드·젬만 허용할지는 TODO로 둔다(범위 밖 재화라 질의응답에서 다루지 않았다).

### ADR-10. 저장 구조(계정별 PlayerPrefs, 상태 값 3개)

- **Context**: ADR-6에서 업그레이드와 같은 모양을 골랐으므로 저장소도 `PlayerPrefsCurrencyRepository`·`PlayerPrefsUpgradeRepository`처럼 계정(이메일)별 키를 쓰는 PlayerPrefs 구현이어야 한다. 출석에서 바뀌는 상태는 사이클 시작일, 받은 칸 수, 마지막 수령일 세 가지다.
- **Decision**:
  - `IAttendanceRepository`(`Save(Attendance)`, `Load(DateTime today)`)를 `4.Domain`에, `PlayerPrefsAttendanceRepository`를 `5.Repository`에 둔다(`0751aaa`에서 구현).
  - 키는 `{이메일}_Attendance_CycleStartDate`, `{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimDate`이고, 날짜는 문화권과 상관없는 `yyyy-MM-dd` 문자열로 저장한다. 아직 받지 않았으면 마지막 수령일은 빈 문자열이다.
  - 세 값을 쓴 뒤 `PlayerPrefs.Save()`를 한 번 부른다.
  - 사이클 시작일이 없거나 읽을 수 없으면, 또는 세 값이 엔티티 생성 규칙에 맞지 않으면 경고를 남기고 오늘 시작하는 새 사이클을 돌려준다.
  - 기획 값(보상)은 저장하지 않는다.
- **Alternatives**:
  - 한 키에 JSON으로 저장(B안의 저장 방식): 반쪽 저장이 없지만 기존 저장소와 모양이 달라 고르지 않았다.
  - 마지막 접속일(`LastVisitDate`)도 저장: 자동 팝업 조건은 마지막 수령일로, 사이클 시작은 사이클 시작일로 판정할 수 있어 필요 없다고 보고 고르지 않았다.
- **Consequences**:
  - 좋은 점: 재화·업그레이드 저장소와 같은 모양이라 읽기 쉽고, 저장 값이 사람이 읽을 수 있는 형태다.
  - 좋은 점: 저장 값이 깨져도 예외 없이 새 사이클로 시작한다.
  - 단점: 세 키를 따로 쓰므로 한 묶음 저장이 보장되지 않는다. `PlayerPrefs.Save()` 전에 앱이 비정상 종료되면 일부만 남을 수 있다. 이때는 엔티티 검증에 걸려 새 사이클로 시작하므로 진행도를 잃을 수 있다.
  - 단점: 저장 형식의 버전 정보가 없어, 나중에 형식을 바꾸면 이전 값 처리를 따로 만들어야 한다.

### ADR-11. 팝업을 HUD 아래 중첩 Canvas로 두기

- **Context**: ADR-6의 구조 선택으로 정해지지 않는 씬 배치 결정이다. 프리팹 원본 Canvas는 World Space이고 Canvas Scaler가 없다. HUD는 Screen Space Overlay이고 Canvas Scaler(Scale With Screen Size, 1080×2400, Match 0.5)가 있다. 처음에는 `--- UI ---/UI_AttendancePopup` 인스턴스를 독립 Canvas(Screen Space Overlay, Sorting Order 10)로 덮어쓰고 HUD와 같은 Canvas Scaler를 덧붙였다(이슈 1). 화면 연결 단계(2026-12-08)에서 팝업을 HUD 아래로 옮겼다.
- **Decision**: 팝업을 `--- UI ---/HUD/UI_AttendancePopup`(비활성)에 HUD의 중첩 Canvas로 둔다.
  - HUD의 마지막 자식으로 두어 TopBar·Panel보다 위에 그린다. 중첩 Canvas는 Override Sorting이 꺼져 있어 Sorting Order 10은 쓰이지 않고 형제 순서로 그린다.
  - RectTransform은 화면 전체로 늘린다(anchor 0~1, size 0, scale 1). 독립 Canvas일 때는 Unity가 크기를 화면에 맞춰 주지만, 중첩 Canvas에서는 저장된 값(0)이 그대로 쓰여 팝업이 보이지 않기 때문이다.
  - 크기 비율은 HUD의 Canvas Scaler(1080×2400, Match 0.5)를 따른다. 인스턴스에 붙어 있는 Canvas Scaler는 중첩 Canvas에서 효과가 없으므로 값에 기대지 않는다.
  - 프리팹 원본은 고치지 않는다(씬 인스턴스의 덮어쓰기로만 바꾼다).
- **Alternatives**:
  - `--- UI ---` 아래 독립 Canvas로 두기(처음 결정): 확정 스펙 5장의 "`--- UI ---` 아래" 배치와 맞고 HUD 레이아웃과 섞이지 않는다는 장점이 있다. 하지만 Canvas Scaler 값을 HUD와 두 곳에서 따로 들어야 하고, 사람이 화면 연결 단계에서 HUD 아래 배치를 골라 바꿨다.
  - 인스턴스를 지우고 프리팹을 새로 배치하기: 깨끗하게 다시 시작할 수 있지만, 이미 해 둔 덮어쓰기와 필드 연결을 다시 해야 할 뿐 얻는 것이 없어 고르지 않았다.
- **Consequences**:
  - 좋은 점: HUD와 같은 Canvas Scaler 하나로 늘고 줄어, HUD 기준 해상도를 바꾸면 팝업도 함께 바뀐다.
  - 좋은 점: 팝업이 HUD 위에 그려지고 1080×2400 세로 화면에서 잘리지 않는다(화면 연결 단계에서 Play로 확인).
  - 단점: 확정 스펙 5장(`spec-fixed.md`)의 "팝업은 `--- UI ---` 아래" 문장과 어긋난다. 이 PRD가 우선한다.
  - 단점: HUD에 다른 자식을 더할 때 팝업이 마지막 자식으로 남아 있어야 위에 그려진다.
  - 단점: 인스턴스에 효과 없는 Canvas Scaler와 Sorting Order 값이 남아 있어 처음 보는 사람이 헷갈릴 수 있다.
  - 단점: 설정이 씬 인스턴스에만 있어, 다른 씬에 팝업을 놓으면 같은 덮어쓰기를 다시 해야 한다.

---

## 4. Out of Scope

- 서버 시간 사용과 시계 조작 방지(게임 서버 도입 때 `IClock` 구현 교체로 해결)
- 사이클 남은 기간("초기화까지 N일") 표시
- 수령하지 않은 날의 보상 보충이나 소급 수령
- 골드·젬 외 재화(예: `Ruby`) 보상
- 출석 보상 배수, 광고 시청 추가 보상 등 보상 강화
- 연속 출석 보너스, 월간 출석판 등 7일 사이클 외 출석 형태
- 푸시 알림 등 게임 밖 출석 알림
- 프로젝트 범위 밖 기능: 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지, 통계 화면

---

## 5. 용어 정의

| 용어 | 뜻 | 코드 이름 |
| --- | --- | --- |
| 출석 | 그날 보상을 받아 출석을 확정하는 것 | `Attendance`, `AttendanceManager` |
| 사이클 | 시작일 포함 7일 동안 유효한 출석 기간 | `Attendance.CycleDays` |
| 사이클 시작일 | 현재 사이클이 시작된 KST 날짜 | `CycleStartDate` |
| 칸(일차) | 사이클 안의 보상 자리 1~7. 받을 때마다 한 칸씩 나아간다 | `UI_AttendanceSlot` |
| 받은 칸 수 | 이번 사이클에서 받은 칸의 수(0~7) | `ClaimedCount` |
| 마지막 수령일 | 마지막으로 보상을 받은 KST 날짜 | `LastClaimDate` |
| 수령 | `ClaimButton`을 눌러 보상을 받고 출석을 확정하는 행동 | `ClaimAttendanceRewardUseCase` |
| 접속 | 로그인한 상태로 `GameScene`에 들어오거나, 켜 둔 채 날짜가 바뀌거나, 다른 날 앱으로 돌아오는 것 | — |
| KST 날짜 | UTC+9 기준 날짜. 자정에 바뀐다 | `KstCalendar` |
| 시계 | 지금 시각(UTC)을 알려 주는 것. 기기 시계와 서버 시계를 바꿔 끼울 수 있다 | `IClock`, `SystemClock` |
| 보상 테이블 | 1~7일차 보상(재화 종류와 금액)을 담은 기획 값 에셋 | `AttendanceRewardTableSO`, `AttendanceRewardSpec` |
| 재화 | 골드·젬 등 보상으로 주는 값 | `Currency`, `CurrencyType` |
| 레드닷 | HUD 출석 버튼 위의 받을 보상 있음 표시 | `RedDot` |
