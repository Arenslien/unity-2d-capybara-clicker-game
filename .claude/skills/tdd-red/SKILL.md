---
name: tdd-red
description: 승인된 테스트 시나리오(docs/features/{기능}/issue-{N}.md)를 실패하는 NUnit EditMode 테스트로 바꾼다. 시그니처대로 NotImplementedException만 던지는 빈 껍데기(stub)를 만들어 테스트를 컴파일되게 하고, 새 테스트가 "구현이 없어서" 실패하는지 돌려서 확인한다. "/tdd-red 1", "실패하는 테스트 작성", "레드 단계", "시나리오를 테스트로"처럼 test-scenarios 다음 단계에서 쓴다. 구현은 하지 않는다.
argument-hint: <이슈 번호>
---

# 실패하는 테스트 (tdd-red)

`test-scenarios`에서 승인된 시나리오를 **실패하는 테스트 코드**로 바꾼다. 테스트가 컴파일되도록 시그니처대로 stub만 만들고, 새 테스트가 모두 `NotImplementedException` 때문에 실패하는지 확인한 뒤 멈춘다. 테스트를 통과시키는 구현(green)은 이 Skill의 일이 아니다.

입력: 이슈 번호 `$ARGUMENTS` (예: `/tdd-red 1` → `docs/features/{기능}/issue-1.md`)

## 원칙

- **테스트 파일과 stub만 만든다.** stub에는 구현을 넣지 않는다. 씬, 프리팹, 에셋(테이블 `.asset` 포함)은 만들지 않는다.
- **시그니처를 바꾸지 않는다.** `issue-{N}.md`의 시그니처가 테스트를 쓰기에 모자라거나 틀렸으면 멈추고 알린다. 몰래 멤버를 더하거나 이름을 바꾸지 않는다.
- **시나리오를 바꾸지 않는다.** 시나리오 하나가 테스트 하나다. 빼거나 합치거나 새로 더하지 않는다. 시나리오가 테스트로 옮길 수 없게 쓰였으면 멈추고 알린다.
- **기존 테스트와 기존 코드의 동작을 깨지 않는다.** 기존 타입에 멤버를 더하는 stub은 그 멤버만 더한다.
- **문서는 고치지 않는다.** `issue-{N}.md`의 체크 상자도 그대로 둔다(통과는 green 단계의 일이다).
- **커밋은 요청받을 때만 한다.** 브랜치를 새로 만들지 않고 main에 커밋한다. 커밋 메시지는 `test: 설명` 형식이며, stub과 테스트를 한 커밋에 넣어 따로 컴파일되게 한다. 새 `.cs`의 `.meta`도 함께 커밋한다.
- **답변과 주석은 한국어로 쓴다.**

## 먼저 읽을 것

- `docs/features/{기능}/issue-{N}.md`: 정한 것, 시그니처, 테스트 시나리오, 테스트 파일 자리
- `CLAUDE.md`: 코드 규칙(이름, 중괄호, 접근 제한자, 한국어 주석)
- `.claude/rules/outgame.md` 또는 `.claude/rules/ingame.md`: 코드 자리의 규칙
- 기존 테스트 `Assets/02.Scripts/Tests/Editor/`: 이름·주석·`Assert` 쓰는 모양. 특히 `AttendanceTests.cs`
  - 이 폴더에는 asmdef가 없다. `Editor` 폴더라 `Assembly-CSharp-Editor`로 컴파일되고 게임 코드(`Assembly-CSharp`)를 바로 참조한다.

## 과정

### 0단계. 시작 조건 확인 — 막히면 멈춤

1. `$ARGUMENTS`가 비었거나 숫자가 아니면 멈추고 이슈 번호를 묻는다.
2. `docs/features/*/issue-{N}.md`를 찾는다. 여럿이면 어느 기능인지 묻는다(`/tdd-red attendance 1`처럼 함께 주면 그것을 쓴다). 없으면 `/test-scenarios {N}`을 먼저 하라고 알리고 멈춘다.
3. 파일의 상태가 **"시나리오 확정"이 아니면** 멈추고, 시나리오 승인을 먼저 받으라고 알린다.
4. **테스트 파일 자리**가 `issue-{N}.md`에 적혀 있는지 본다. 없으면 자리를 제안하고(예: 대상 타입마다 `Assets/02.Scripts/Tests/Editor/{대상}Tests.cs`, 같은 도메인의 기존 테스트 파일에 더하기) 사람이 정할 때까지 멈춘다. 정해지면 그 자리를 쓰고, 보고할 때 `issue-{N}.md`에 적어 두기를 권한다(직접 고치지 않는다).
5. Unity Editor가 이 프로젝트로 열려 있고 테스트를 돌릴 수 있는지 확인한다(Unity Editor MCP의 `editor_status`, 또는 `unity` CLI). 돌릴 수 없으면 stub과 테스트까지만 만들고 4단계를 못 했다고 보고한다.

### 1단계. 시그니처와 시나리오 읽기

`issue-{N}.md`에서 다음을 뽑아 둔다.

- 파일별 타입과 멤버(새로 만듦 / 고침)
- 시나리오 목록(정상 / 경계 / 예외)과 그 대상 멤버
- "이미 있는 테스트로 충족"이라고 표시된 시나리오: 새 테스트를 만들지 않고, 그 기존 테스트가 있는지만 확인한다

### 2단계. stub 만들기

시그니처의 **모든 파일**을 시그니처대로 만든다. 목적은 테스트가 컴파일되게 하는 것이다.

- 메서드·생성자·프로퍼티 본문에는 `throw new NotImplementedException();`만 둔다. 프로퍼티는 `=> throw new NotImplementedException();`로 쓴다.
- 이벤트(`event Action<...>`), 상수, `[SerializeField] private` 필드, 상속·구현 관계, `[Serializable]`·`[CreateAssetMenu]` 같은 특성은 시그니처대로 그대로 둔다. 이것들은 구현이 아니라 모양이다.
- `NotImplementedException`을 던지면 Unity 자체가 깨지는 곳은 본문을 비워 두고 보고할 때 밝힌다.
  - Unity 직렬화가 부르는 매개변수 없는 생성자(예: `[Serializable]` 기획 값 클래스의 `Xxx()`)
  - 필드 초기화(예: `= new List<...>()`)는 그대로 둔다
- MonoBehaviour의 Unity 메서드(`Awake`, `Start`, `OnDestroy`)도 `throw new NotImplementedException();`로 둔다. 이 Skill은 씬에 붙이지 않으므로 Play에 영향이 없다. 자식 `Awake`는 `protected override void Awake()`로 쓰고, 첫 줄 `base.Awake();` 다음에 던진다.
- **고침** 파일은 시그니처에 적힌 멤버만 더한다. 기존 멤버는 건드리지 않는다.
- 코드 규칙을 지킨다: 클래스 위에 무엇을 하는 클래스인지 한국어 한 줄, `private` 명시, `_camelCase` 필드, 중괄호는 새 줄, 공백 4칸. 클래스 설명 주석은 stub이 아니라 완성된 클래스를 설명하는 말로 쓴다.
- 파일은 Unity 밖에서 만들어도 된다. Unity가 새로고침할 때 `.meta`를 만든다.

### 3단계. 시나리오를 NUnit 테스트로 바꾸기

시나리오 하나를 `[Test]` 메서드 하나로 바꾼다.

- **자리**: 0단계에서 확인한 테스트 파일. 새 파일이면 `using NUnit.Framework;`와 클래스 위 한 줄 주석("…을 확인하는 테스트.")을 단다.
- **순서**: 파일 안에서 정상 → 경계 → 예외 순서로 둔다.
- **이름**: 시나리오의 「조건이면 기대 동작이다」를 공백 대신 밑줄로 이은 한국어 메서드 이름이다(기존 테스트처럼).
  - 예: `[정상] AttendanceRewards.GetReward — 기획 테이블에서 2일차면 Currency(Gem, 20)을 돌려준다` → `기획_테이블에서_2일차면_CurrencyGem_20을_돌려준다`
  - 원문 그대로는 C# 이름이 될 수 없을 때만 아래 규칙으로 최소한만 고친다.
  - C# 이름에 쓸 수 없는 글자(백틱, 괄호, 쉼표, 마침표, 따옴표, `-`, `~`, `·`)는 뺀다. 음수는 `음수_10`처럼, 소수점은 `0점5`처럼 말로 바꾼다.
  - 숫자로 시작하면 안 되므로 그때는 대상 이름을 앞에 붙인다(예: `GetReward_8일차면_ArgumentOutOfRangeException을_던진다`).
  - 같은 클래스 안에서 이름이 겹치면 대상 이름을 앞에 붙여 나눈다.
  - 원문을 바꾼 이름은 보고할 때 「시나리오 → 메서드 이름」으로 모두 밝힌다.
- **본문**: 기존 테스트처럼 단계마다 한국어 주석을 단다.
  - `// 준비: …` → `// 실행: …` → `// 확인: …`
  - 예외를 확인할 때처럼 실행과 확인이 한 줄이면 `// 준비: …` 다음에 `// 실행·확인: …`으로 쓴다.
- **값**: 시나리오에 적힌 구체적인 값(일차, 금액, 재화 종류, 줄 수)을 그대로 쓴다. 여러 테스트가 같은 준비 값(예: 기획 테이블 일곱 줄)을 쓰면 테스트 클래스 안에 `private static` 도우미 하나로 묶어도 된다. 그 이상 잘게 쪼개지 않는다.
- **예외 확인**: `Assert.Throws<정확한 예외 타입>(...)`을 쓴다. `Assert.Catch`, `Assert.Throws<Exception>`, `Assert.That(..., Throws.Exception)`처럼 아무 예외나 받는 확인은 쓰지 않는다. `NotImplementedException`에도 통과해서 레드가 되지 않는다. 메시지 내용을 확인하는 시나리오(예: "메시지에 '4일차'가 있다")는 `Assert.Throws`가 돌려준 예외의 `Message`를 `Does.Contain`으로 확인한다.
- **"예외 없이 만들어진다"**: `Assert.DoesNotThrow(...)`로 쓴다.
- **한 테스트는 한 시나리오만** 확인한다. 시나리오 밖의 것을 덤으로 확인하지 않는다.
- PlayerPrefs를 쓰는 테스트(저장소 왕복 등)는 테스트용 키만 쓰고 `[TearDown]`에서 지운다.

### 4단계. 돌려서 레드 확인

1. Unity에 새로고침·컴파일을 시킨다(Unity Editor MCP `script_recompile` 또는 `asset_import`/새로고침). Console(`console_get`)에 컴파일 오류가 없어야 한다. 오류가 있으면 고치고 다시 컴파일한다.
2. EditMode 테스트를 **모두** 돌린다(Unity Editor MCP `test_run` EditMode, 끝날 때까지 `test_status`).
3. 결과를 나눠 본다.
   - **새 테스트**: 모두 실패해야 하고, 실패 이유가 「구현이 없어서」여야 한다. 다음 둘을 그런 실패로 본다.
     - `NotImplementedException`이 테스트 밖으로 나와 실패함
     - `Assert.Throws<기대 예외>`가 기대 예외 대신 `NotImplementedException`을 받아 실패함
   - 컴파일 오류, `NullReferenceException`, 잘못된 기대값처럼 **다른 이유로 실패하면 테스트를 고친다.** 테스트 쪽 실수(준비 값, null 전달, 잘못된 타입)인지 보고, stub에 구현을 넣어 고치지 않는다.
   - **처음부터 통과하는 새 테스트**가 있으면 지우거나 억지로 실패시키지 않는다. 왜 통과하는지 밝힌다(예: 컴파일러가 만든 기본 동작, 비워 둔 직렬화 생성자, 이미 있는 구현으로 충족, 아무 예외나 받는 확인). 테스트가 잘못 쓰였으면(예: `Assert.Catch`) 고치고, 그렇지 않으면 보고에 남긴다.
   - **기존 테스트**는 모두 통과해야 한다. 실패하면 stub(특히 고침 파일)이 기존 동작을 깼는지 보고 고친다.
4. 커밋 검사가 막지 않도록 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 돌린다. 경고가 나오면 고친다(이 검사는 UnityEngine을 모르므로 Unity 컴파일 확인을 대신하지 않는다).

### 5단계. 보고 — 끝

결과를 다음 한 줄로 먼저 알린다.

> 새 테스트 {N}개 중 {N}개 실패, 기존 테스트 {N}개 통과

이어서 짧게 적는다.

- 만든·고친 파일(stub, 테스트, 생성된 `.meta`)
- 「구현이 없어서」가 아닌 이유로 실패하던 테스트와 고친 내용
- 처음부터 통과한 새 테스트와 그 이유
- 비워 둔 stub 본문(직렬화 생성자 등)과 이유
- 원문에서 바꾼 테스트 메서드 이름
- 커밋 여부(요청이 없었으면 "커밋하지 않음")

여기서 멈춘다. 테스트를 통과시키는 구현은 사람이 따로 요청할 때 시작한다.
