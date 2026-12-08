# 출석 체크 기능 명세 (정리본)

원본 기능 정의서는 `spec-original.md`이고, 이 문서는 질의응답으로 정한 내용을 반영한 구현 기준이다.

---

## 1. 출석 규칙

### 날짜 기준

- 하루는 **한국 시간(KST, UTC+9) 자정**에 바뀐다. 기기 시간대와 상관없다.
- 시각은 `IClock`으로 읽는다. 지금은 기기 시계(`SystemClock`)를 쓰고, 게임 서버를 도입하면 서버 시간 구현으로 바꾼다.

### 7일 기간제 사이클

- 사이클은 **시작일부터 7일 동안** 유효하다(시작일 포함 7개 날짜).
- 사이클 안에서는 하루에 한 번, 받은 칸의 다음 칸 보상을 받는다(누적 방식). 빠진 날이 있어도 리셋하지 않는다.
- 시작일로부터 7일이 지나면 받은 칸 수와 상관없이 사이클이 끝난다.
- 사이클이 없거나 끝났으면 **그 뒤 처음 접속한 날**이 새 사이클의 시작일이 된다. 수령하지 않아도 접속하면 시작한다.
  - 접속: 로그인한 상태로 `GameScene`에 들어오거나, 게임을 켜 둔 채 KST 자정을 넘기거나, 다른 날에 앱으로 돌아오는 것.
- 7일 연속 출석하면 7칸을 모두 받고, 8일째에 초기화된다(원본 스펙의 "7일차까지 받으면 다음 날 초기화").

예: 1 → 3 → 6 → 10일에 접속해서 모두 수령한 경우

| 날짜 | 사이클 | 결과 |
| --- | --- | --- |
| 1일 | 새 사이클(1~7일) | 1일차 보상 |
| 3일 | 같은 사이클 | 2일차 보상 |
| 6일 | 같은 사이클 | 3일차 보상 |
| 8일 | 사이클 종료 | 접속하지 않음(대기) |
| 10일 | 새 사이클(10~16일) | 1일차 보상 |

### 출석 확정

- `ClaimButton`(보상 수령)을 눌러야 그날 출석이 확정되고 보상을 받는다.
- 팝업을 닫고 받지 않았다면 그날은 출석하지 않은 날이다.

### 시계 조작

- 대응하지 않는다. 서버 시간을 도입하면 해결한다.
- 시계를 되돌려도 예외나 저장 데이터 손상은 생기지 않는다.

## 2. 보상

기획 테이블 `Assets/08.Data/AttendanceRewardTable.asset`(`AttendanceRewardTableSO`)에 7줄로 둔다.

| 일차 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 보상 | 젬 10 | 젬 20 | 골드 10,000 | 젬 30 | 젬 40 | 골드 20,000 | 젬 50 |

- 테이블이 정확히 7줄이 아니거나 금액이 0 이하이면 매니저가 `Awake`에서 예외를 던진다.
- 화면 글자는 프리팹에 적힌 값 대신 테이블 값으로 채운다.

## 3. 저장

계정(이메일)별 PlayerPrefs 키에 저장한다. 기획 값(보상)은 저장하지 않는다.

| 값 | 키 | 형식 |
| --- | --- | --- |
| 사이클 시작일 | `{이메일}_Attendance_CycleStartDate` | `yyyy-MM-dd` (KST 날짜) |
| 받은 칸 수(0~7) | `{이메일}_Attendance_ClaimedCount` | int |
| 마지막 수령일 | `{이메일}_Attendance_LastClaimDate` | `yyyy-MM-dd`, 없으면 빈 문자열 |

- 값이 없거나 깨졌으면 오늘 시작하는 새 사이클로 본다.

## 4. 화면 흐름

### 팝업 열기·닫기

- HUD의 `AttendanceButton`을 누르면 `UI_AttendancePopup`이 나타난다.
- `CloseButton`을 누르면 사라진다.
- 오늘 아직 수령하지 않았으면 `GameScene`에 들어올 때마다 자동으로 나타난다(그날 첫 접속 포함).
- 게임을 켜 둔 채 KST 자정이 지나면(앱 복귀 포함) 날짜를 다시 계산하고, 받을 수 있으면 자동으로 나타난다.

### HUD `RedDot`

- 오늘 받을 수 있으면 켜고, 수령하면 끈다.

### 팝업 표시

| 대상 | 상태 | 표시 |
| --- | --- | --- |
| 칸 | 받은 칸 | `Check`(`DoneCover`, `CheckIcon`) 켬 |
| 칸 | 오늘 받을 칸(받을 수 있을 때만) | `Highlight`(`ReadyBg`, `Sparkle`) 켬 |
| 칸 | 나머지 | 기본 모습 |
| 칸 글자 | 항상 | `Day` "N일차", `Amount` "+금액", `Coin` 아이콘은 재화 종류(골드·젬) |
| `ClaimButton` | 받을 수 있음 | 누를 수 있음, `Label` "보상 수령" |
| `ClaimButton` | 오늘 이미 받음 | `interactable = false`, `Label` "수령 완료" |
| `MessageText` | 받을 수 있음 | "오늘 출석 보상을 받으세요." |
| `MessageText` | 받음 | "내일 다시 와 주세요." |

- 수령한 뒤 팝업은 닫지 않고 바뀐 상태를 보여 주며, `Confetti` 연출을 잠깐 보여 준다.
- 사이클 남은 기간("초기화까지 N일")은 표시하지 않는다.

## 5. 설계

아웃게임 구조(`.claude/rules/outgame.md`)를 따른다.

| 계층 | 위치 | 구성 |
| --- | --- | --- |
| 1.Presentation | `Assets/02.Scripts/UI/Attendance/` | `UI_AttendancePopup`, `UI_AttendanceSlot`, `UI_AttendanceButton` |
| 2.UseCase | `Outgame/Attendance/2.UseCase/` | `ClaimAttendanceRewardUseCase`: 수령 가능 확인 → 출석 기록 → 재화 지급 |
| 3.Manager | `Outgame/Attendance/3.Manager/` | `AttendanceManager`: 상태 보유, 날짜 변경 감지, `OnAttendanceChanged`·`OnDayChanged` 이벤트 |
| 4.Domain | `Outgame/Attendance/4.Domain/` | `Attendance` 엔티티, `KstCalendar`, `IClock`, `IAttendanceRepository`, `AttendanceRewardSpec`, `AttendanceRewardTableSO` |
| 5.Repository | `Outgame/Attendance/5.Repository/` | `PlayerPrefsAttendanceRepository`, `SystemClock` |

- 날짜 규칙(사이클 시작·종료, 하루 한 번 수령)은 `Attendance` 엔티티에 모으고 EditMode 테스트로 확인한다.
- 날짜 변경은 다음 KST 자정에 맞춘 타이머와 앱 복귀(`OnApplicationFocus`·`OnApplicationPause`)로 감지한다.
- 수령할 때 UseCase는 그 순간의 시계로 다시 확인하므로, 날짜가 지난 팝업으로 두 번 받을 수 없다.

### 씬 배치

- `AttendanceManager`는 `GameScene`의 `--- Manager ---` 아래에 둔다.
- `UI_AttendancePopup` 프리팹 인스턴스는 `--- UI ---` 아래에 비활성으로 두고, HUD 위에 그려지도록 화면 공간 Canvas로 덮어쓴다(프리팹 원본 Canvas는 World Space이고 Canvas Scaler가 없다).
