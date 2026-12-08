# 출석 체크 기능 정의서

---

## 기능 개요

하루에 한 번 출석하면 보상을 받는다. 7일이 한 사이클이다.

## 기능 요구사항

- `GameScene`에서 `HUD`의 `AttendanceButton`을 누르면 `UI_AttendancePopup` 오브젝트가 나타난다.
- `UI_AttendancePopup`의 `CloseButton`을 누르면 `UI_AttendancePopup` 오브젝트가 사라진다.
- 하루 중 게임에 처음으로 접속한다면 자동으로 출석체크 창이 나타난다.
- 출석 방식은 누적 출석 방식이다.
- 7일차 보상까지 다 받았다면 7일을 모두 접속한 것이므로. 다음 날에 초기화가 된다.

## 비고