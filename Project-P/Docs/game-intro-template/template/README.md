# AXIS

**달리던 길이 끝나면 벽을 타고 오르세요. 네 방향으로 꺾이는 코스에서 빨간 함정을 피해 세 스테이지를 완주하는 게임입니다.**

![AXIS 표지](docs/images/cover.png)

| 한눈에 보기 | 내용 |
| --- | --- |
| 장르 | 2D 액션 플랫폼 게임 |
| 인원 · 언어 | 1인 · 게임 내 영어 |
| 실행 환경 | PC용 Unity 에디터 · 키보드 |
| 코스 | 3개 스테이지 · 총 12개 구간 · 384m |
| 프로젝트 버전 | 1.0 |
| 개발 도구 | Unity 6000.3.15f1 |

<!-- ▼▼▼ 스토어 구역 시작 ▼▼▼ -->

## 이런 게임입니다

노란 캐릭터를 조종해 오른쪽으로 달리고, 벽을 타고 올라가 왼쪽으로 달린 뒤, 마지막 통로로 뛰어내리세요. 세 스테이지를 모두 통과하면 **ALL CLEAR**가 뜹니다. 빨간 함정에 한 번이라도 닿으면 그 스테이지의 첫 구간부터 다시 도전해야 합니다.

같은 구간을 여러 번 달리며 점프할 위치와 속도를 조금씩 조정하는 재미를 좋아하는 분께 추천합니다.

## 특징

**바닥을 넘은 뒤에는 천장을 살피세요**

가로 구간에서는 캐릭터가 자동으로 달립니다. 진행 방향 키를 누르면 빨라지고 반대 방향 키를 누르면 느려집니다. 바닥의 함정을 넘은 뒤 천장에서도 함정이 내려오니, 두 번째 점프를 언제 쓸지 정하세요.

![오른쪽으로 달리며 바닥 함정을 넘는 장면](docs/images/screenshot-1.png)

**올라갈 때는 발판으로, 내려갈 때는 브레이크로 벽을 쓰세요**

상승 구간에서는 벽에 닿았을 때 Space를 눌러 반대편으로 뛰어오를 수 있습니다. 하강 구간에서는 벽에 붙어 미끄러지면 낙하 속도가 줄어듭니다. 아래쪽 함정의 위치를 보고 어느 쪽으로 떨어질지 결정하세요.

![상승 통로에서 왼쪽 벽을 차고 오르는 장면](docs/images/screenshot-2.png)

**같은 네 방향, 더 길어지는 코스**

첫 스테이지는 한 구간이 24m입니다. 두 번째는 32m, 마지막은 40m로 늘어납니다. 화면 위쪽의 진행 막대와 거리 표시로 현재 스테이지에서 얼마나 더 가야 하는지 확인하세요.

![세 번째 스테이지 160m를 완주한 뒤의 ALL CLEAR 화면](docs/images/screenshot-3.png)

*위 세 장은 게임 코드와 씬 설정을 바탕으로 재구성한 예시 화면입니다. 거리와 속도는 예시 값입니다.*

## 조작법

![AXIS 키보드 조작법](docs/images/controls.png)

- **시작** — 첫 화면에서 Space를 누릅니다.
- **이동** — A와 D 또는 ←와 →를 씁니다. 가로 구간에서는 속도를, 세로 구간에서는 좌우 위치를 조절합니다.
- **점프** — Space로 뛰고 공중에서 한 번 더 누르면 2단 점프를 합니다. 왼쪽 아래 노란 막대가 남은 점프 횟수입니다.
- **벽 점프** — 세로 구간에서 벽에 닿은 상태로 Space를 누릅니다.
- **재도전** — 플레이 중이거나 GAME OVER가 떴을 때 R을 누르면 현재 스테이지 처음으로 돌아갑니다.
- **다음 스테이지** — STAGE CLEAR에서 Space를 누릅니다. ALL CLEAR에서 누르면 첫 스테이지부터 다시 시작합니다.

## 플레이 환경

- 키보드로만 조작합니다. 게임패드와 터치 입력은 지원하지 않습니다.
- 진행 상황은 저장되지 않습니다. 게임을 종료하고 다시 열면 첫 스테이지부터 시작합니다.
- 현재 버전에는 배경 음악과 효과음이 없습니다.

## 제작 및 출처

- **게임 그래픽** — Unity에서 사각형 스프라이트와 코드로 캐릭터, 레일, 함정, 화면 표시를 그립니다.
- **소개 이미지** — 제공된 게임 소개 템플릿의 구성을 참고해 AI 코딩 도구로 제작했습니다. 이미지에는 맑은 고딕, Arial, Arial Black, Segoe UI Symbol을 사용했습니다.
- **문서** — AI 코딩 도구를 사용해 프로젝트의 스크립트와 씬 설정을 바탕으로 작성했습니다.

## In English

**AXIS — Run right, climb up, race left, then drop through a shaft of red hazards.**

- Adjust your running speed to clear floor traps without hitting the ceiling.
- Kick off walls to climb and slide down them to slow your fall.
- Complete three stages of 96, 128 and 160 metres. Touch a red block and you retry the current stage.
- **Controls** — Use A/D or the arrow keys to steer or change speed. Press Space to start, jump, double jump, wall jump or advance after a clear. Press R to retry.
- **Platform** — Unity Editor on desktop, keyboard only.

<!-- ▲▲▲ 스토어 구역 끝 ▲▲▲ -->

## 개발 정보

### 만든 환경

| 항목 | 설정 |
| --- | --- |
| Unity | 6000.3.15f1 |
| 렌더링 | Universal Render Pipeline 17.3.0 |
| 입력 | Input System Package (New) 1.19.0 |
| 시작 씬 | [SampleScene.unity](../../../Assets/Scenes/SampleScene.unity) |
| Web 기본 화면 | 960 × 600 |

### 폴더 구조

```text
Project-P/
├─ Assets/
│  ├─ Axis/          레벨 생성, 이동, 화면 표시
│  │  └─ Editor/    레벨 편집 도구
│  ├─ Scenes/        시작 씬
│  └─ Settings/      렌더링 설정
├─ Packages/         Unity 패키지 목록
├─ ProjectSettings/  입력 및 빌드 설정
└─ Docs/game-intro-template/template/
   ├─ docs/images/   소개 이미지와 썸네일
   └─ README.md
```

### 열어 보기

1. [PlatformUnity 저장소](https://github.com/Peachy-B/PlatformUnity)를 내려받습니다.
2. Unity Hub에서 **Projects → Add → Add project from disk**를 선택하고 저장소 안의 `Project-P` 폴더를 엽니다.
3. Unity 6000.3.15f1에서 `Assets/Scenes/SampleScene.unity`를 엽니다.
4. **Play**를 누르고 Game 창을 클릭한 뒤 **Space**로 출발합니다.

### 코드 둘러보기

| 스크립트 | 적용 대상 | 역할 |
| --- | --- | --- |
| [AxisLevel.cs](../../../Assets/Axis/AxisLevel.cs) | AXIS | 구간 설정을 읽어 벽과 함정을 만들고 실행 시 캐릭터와 카메라를 준비합니다. |
| [AxisRunner.cs](../../../Assets/Axis/AxisRunner.cs) | Runner | 이동과 점프를 처리하고 충돌 및 도착 여부에 따라 게임 상태를 바꿉니다. |
| [AxisDisplay.cs](../../../Assets/Axis/AxisDisplay.cs) | AxisRunner의 일부 | 거리, 속도, 점프 잔량, 시작 및 결과 화면을 그립니다. |
| [AxisHazard.cs](../../../Assets/Axis/AxisHazard.cs) | Trap | 충돌한 물체가 함정인지 구분하는 표시입니다. |
| [AxisBuilder.cs](../../../Assets/Axis/Editor/AxisBuilder.cs) | Unity 에디터 | 구간 설정을 검사하고 씬에 코스를 미리 생성합니다. |

### 주요 값

| 항목 | 기본값 | 변경 위치 |
| --- | --- | --- |
| 달리기 속도 · 가속도 | 10 · 58 | AxisRunner.cs의 `runSpeed`, `acceleration` |
| 점프 속도 · 벽을 차는 수평 속도 | 16 · 10 | `jumpSpeed`, `wallSpeed` |
| 벽에서 미끄러지는 속도 · 최대 낙하 속도 | 2 · 19 | `slideSpeed`, `fallLimit` |
| 구간 폭 | 8 | AXIS → Axis Level → Sections → Width |
| 구간 길이 | 24 · 32 · 40 | 각 구간의 Length |
| 함정 위치와 크기 | 구간별로 다름 | 각 구간의 Traps → Distance, Length, Depth |

코스를 수정할 때는 Play 모드를 종료하고 Hierarchy에서 **AXIS**를 선택합니다. **Sections**의 값을 바꾼 뒤 **Build / Rebuild Level**을 누르면 Scene 창에서 배치를 확인할 수 있습니다. **Stage End**를 켠 구간이 끝나면 다음 스테이지로 넘어가기 전에 결과 화면이 표시됩니다.

### 배포용 이미지

[가로형 썸네일 1280 × 720](docs/images/thumbnail.png) · [표지 630 × 500](docs/images/cover.png) · [조작법 960 × 600](docs/images/controls.png)

