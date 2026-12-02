# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 프로젝트 개요

카피바라 클리커 — Unity 2D 클리커 게임. 현재는 초기 단계로, 폴더 구조와 커밋 검사 환경만 갖춰져 있고 게임 코드는 `Assets/02.Scripts/Test.cs` 뿐이다.

- Unity 에디터: **6000.3.22f1** (`ProjectSettings/ProjectVersion.txt`)
- 렌더 파이프라인: URP 2D (`Assets/Settings/Renderer2D.asset`, `UniversalRP.asset`)
- 입력: **새 Input System 전용** (`activeInputHandler: 1`). 레거시 `UnityEngine.Input` API는 쓰지 않는다. 액션 정의는 `Assets/Settings/InputSystem_Actions.inputactions`.
- UI 텍스트: TextMesh Pro
- 빌드에 포함된 씬: `Assets/01.Scenes/SampleScene.unity` 하나
- 기본 해상도 1920×1080

## 폴더 구조 규칙

`Assets/` 아래 직접 만든 리소스는 번호 접두사 폴더에 둔다.

| 폴더 | 용도 |
|---|---|
| `01.Scenes` | 씬 |
| `02.Scripts` | 게임 C# 코드 (lint 대상은 이 폴더뿐) |
| `03.Prefabs` / `04.Sprites` / `05.Animations` / `06.Audio` / `07.Font` / `08.Data` | 각 리소스 |

`Assets/AssetStore/Capybara_Clicker_Asset/`은 외부 에셋 팩(프리팹·스프라이트·애니메이션·오디오·폰트)이다. 원본은 수정하지 말고 필요하면 위 번호 폴더로 복사/파생해서 쓴다. `Assets/Settings`, `Assets/TextMesh Pro`는 Unity/패키지가 생성한 것이다.

에셋을 추가·이동·삭제할 때는 `.meta` 파일을 함께 다뤄야 한다(GUID 참조가 깨지지 않도록). 가능하면 Unity 에디터(또는 unity-editor-mcp 도구)를 통해 조작한다.

## 코드 스타일 (`.editorconfig`)

`Assets/02.Scripts/**.cs`에만 적용된다.

- 들여쓰기 스페이스 4칸, 여는 중괄호는 항상 새 줄(Allman)
- 인터페이스 멤버가 아닌 모든 멤버에 접근 제한자 명시 (IDE0040) — Unity 메시지 메서드도 `private void Start()`처럼 쓴다
- private 필드: `_camelCase`
- private `const`, private `static readonly`: `PascalCase`
- 위 규칙 위반은 warning이며, 커밋 훅에서 실패 처리된다

## 커밋 검사 (Husky.Net + dotnet format)

`core.hooksPath`가 `.husky`로 설정되어 있고, `.husky/pre-commit`이 다음을 실행한다.

```sh
dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn
```

- `Tools/Lint/Lint.csproj`는 **검사 전용** 프로젝트다. `Assets/02.Scripts/**/*.cs`만 컴파일 항목으로 포함하며 Unity 빌드와는 무관하다. Unity가 생성하는 `*.csproj`/`*.sln`은 gitignore 대상이지만 이 파일만 예외로 커밋된다.
- 커밋 전에 직접 검사: 위 명령 그대로 실행
- 자동 수정: `dotnet format Tools/Lint/Lint.csproj --severity warn`
- 새 클론에서 훅 설치: `dotnet tool restore` 후 `dotnet husky install` (Husky.Net 버전은 `dotnet-tools.json`에 고정)
- 훅은 Husky.Net 방식(`.husky/_/husky.sh`)으로 동작한다. npm 관련 파일(`package.json`, `package-lock.json`, `node_modules/`)은 로컬 전용이며 `.gitignore` 대상이므로 커밋하지 않는다.
- `.husky/*`는 `.gitattributes`에서 LF로 고정되어 있다. 훅 스크립트를 CRLF로 저장하지 않는다.

## 빌드 / 테스트

- 별도의 CLI 빌드 스크립트는 없다. 빌드·플레이·테스트는 Unity 에디터에서 하거나 unity-editor-mcp 도구(`build_run`, `editor_playmode_start`, `test_run` 등)를 사용한다.
- `com.unity.test-framework`는 설치되어 있으나 아직 테스트 어셈블리(`.asmdef`)나 테스트 코드는 없다.
- 스크립트 수정 후에는 Unity 콘솔(또는 `console_get`)에서 컴파일 에러를 확인한다. `dotnet format` 통과가 Unity 컴파일 성공을 의미하지는 않는다(Lint 프로젝트는 UnityEngine 참조 없이 스타일만 본다).
