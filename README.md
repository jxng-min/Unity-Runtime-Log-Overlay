# 런타임 로그 오버레이

Unity에서 실행 중인 게임 화면 위에 로그를 표시할 수 있는 로그 오버레이입니다.

<img width="1577" height="886" alt="Test" src="https://github.com/user-attachments/assets/a0f435ee-2204-447d-a77e-8fbcdffa9da2" />

<br>
<br>

## 📦 설치 방법

### 방법 1. Runtime Logger 디렉터리 복사

1. 이 레포지터리의 `Runtime Logger` 디렉터리를 다운로드합니다.
2. 다운로드한 디렉터리를 사용할 프로젝트의 Assets/ 하위에 복사합니다.

<br>

### 방법 2. unitypackage 다운로드
1. 이 레포지터리의 `Runtime Logger.unitypackage`를 다운로드합니다.
2. Unity 상단 메뉴의 `Assets` > `Import Package` > `Custom Package...`를 통해 임포트합니다.

<br>
<br>

## 🚀 빠른 시작
1. Package Manager에서 `Samples` > `Basic Overlay` 임포트
2. 샘플 씬을 열거나 `Simple Runtime Logger.prefab`을 씬에 추가
3. `ConsoleHotKeys` 컴포넌트에 InputActionReference 연결
    - Clear Console → `F8`
    - Toggle Console → `F9`

<br>
<br>

## ⚙ 설정 옵션

1. 디버거 설정 옵션
    - 최대 로그 수(Max Log Lines)
    - 타임 스탬프 표시 여부(Show Current Time)
2. 디버거 필터 옵션
    - 로그 출력 여부(Show Log)
    - 경고 출력 여부(Show Warning)
    - 오류/예외 출력 여부(Show Error)
    - 전체 로그 개수 출력 여부(Show Log's total count)
3. 릴리즈 옵션
    - 릴리즈 로그 출력 여부(Enable in release)

<br>
<br>

## 📝 참고 사항
- 기본 폰트는 `exqt.ttf`를 사용하고 있습니다. 로그 정렬을 안정적으로 유지하려면 다른 폰트 사용을 권장합니다.
- 보안상 기본적으로 릴리즈 버전에서는 로그를 출력하지 않습니다.
- 본 패키지는 개인 개발 목적 및 QA용 런타임 디버깅 도구로 제작되었습니다.
