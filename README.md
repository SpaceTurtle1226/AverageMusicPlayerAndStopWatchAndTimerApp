# ⚡ Game Helper - 게임 편의 도구

## 🚀 시작하기

### 요구 사항
- Visual Studio 2022 (또는 2019)
- .NET 6.0 SDK (Windows)
- Windows 10 / 11

### 프로젝트 열기
1. Visual Studio 실행
2. [파일] → [기존 프로젝트 또는 솔루션 열기]
3. `GameHelper.csproj` 선택
4. F5 또는 [빌드] → [솔루션 빌드]

---

## 🎮 기능 안내

### ⏱ 카운트다운 타이머
- 분/초 설정 후 시작
- 10초 이하: 빨간색 경고
- 완료 시: 시스템 소리 + 오버레이 알림
- 프리셋: 30초 / 1분 / 3분 / 5분

### 🔄 쿨타임 타이머
- 스킬 쿨타임 추적용 별도 타이머
- 0에 가까울수록 초록색으로 변환

### 🎵 음악 플레이어
- 폴더 전체 로드 또는 파일 개별 추가
- 지원 형식: MP3, WAV, WMA, FLAC, AAC, M4A
- 셔플 / 반복 재생
- 더블클릭으로 즉시 재생

### ⌨ 전역 단축키 (게임 중에도 동작)
| 단축키 | 기능 |
|--------|------|
| Ctrl+Alt+M | 음악 재생/일시정지 |
| Ctrl+Alt+N | 다음 곡 |
| Ctrl+Alt+T | 빠른 타이머 (60초) |
| Ctrl+Alt+O | 오버레이 토글 |

### 🖥 오버레이 HUD
- 화면 우상단에 반투명으로 표시
- 타이머 현재값 실시간 표시
- 현재 재생 중인 곡 표시
- 드래그로 위치 이동 가능
- X 버튼으로 숨기기

### 📊 세션 통계
- 세션 시작부터 경과 시간
- 완료된 타이머 수
- 핫키 사용 횟수
- 재생된 곡 수
- 이벤트 로그 (최근 200개)

---

## 🗂 파일 구조

```
GameHelper/
├── Program.cs          - 진입점
├── MainForm.cs         - 메인 폼 (UI + 로직)
├── DarkTheme.cs        - UI 테마 스타일
├── HotkeyManager.cs    - 전역 단축키 (Win32 API)
├── MusicPlayer.cs      - MP3 재생 (WinMM API)
├── OverlayForm.cs      - 오버레이 HUD
├── SessionTracker.cs   - 세션 통계 추적
└── GameHelper.csproj   - 프로젝트 파일
```

---

## ⚙️ 커스터마이즈

### 단축키 변경
`MainForm.cs`의 `RegisterHotkeys()` 메서드에서 수정:
```csharp
var mod = HotkeyManager.Modifiers.Ctrl | HotkeyManager.Modifiers.Alt;
_hotkeyManager.Register(mod, Keys.M, () => ToggleMusic());
```

### 오버레이 투명도
`OverlayForm.cs`에서 `this.Opacity = 0.85;` 값 조정 (0.0~1.0)

### 테마 색상
`DarkTheme.cs`에서 색상 변수 수정

---

## 📝 버전 정보
- v1.0 - 초기 릴리즈
- 외부 라이브러리 없음 (순수 WinForms + Win32 API)
