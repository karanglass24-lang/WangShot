# 왕캡(Wang_cap) 인수인계 — 2026-12-10

새 담당자가 바로 이어받을 수 있도록 현재 상태·빌드/테스트·릴리스 절차·알려진 문제를 정리한 문서입니다.
과거 버전(v1.5.0~v1.5.6)의 상세 이력은 맨 아래 **부록**에 요약했습니다.

---

## 0. 한눈에 보기

| 항목 | 값 |
|---|---|
| 제품 표시 이름 | 왕캡 (내부 실행 파일·설치 파일 이름은 `WangShot` 유지 — 인앱 업데이트 호환) |
| 현재 버전 | **1.5.7** |
| 최신 공개 릴리스 | [왕캡 v1.5.7](https://github.com/karanglass24-lang/WangShot/releases/tag/v1.5.7) — 2026-11-20 |
| 릴리스 커밋 | `17dd1d62` |
| 저장소 | https://github.com/karanglass24-lang/WangShot |
| 작업 폴더 | `D:\llm\capture\greenshot` |
| 브랜치 상태 | `main` = `origin/main`, 미커밋 변경 없음 |
| 미배포 작업 | **없음** (v1.5.7까지 배포 완료) |
| 다음 릴리스 | 미정 — v1.6.0 후보는 **12장** |

> ⚠️ **릴리스는 `main` 푸시만으로 자동 실행됩니다.**
> 푸시 직후 같은 워크플로를 수동(`workflow_dispatch`)으로 또 실행하면 `concurrency` 설정 때문에 **푸시로 시작된 실행이 취소**됩니다. v1.5.7 때도 실제로 그렇게 한 번 취소된 뒤 수동 실행으로 배포했습니다.
>
> ⚠️ **`gh` CLI가 이 저장소에서 기본으로 `greenshot/greenshot`(upstream)을 봅니다.**
> 릴리스/실행 조회·수동 실행 시 반드시 `-R karanglass24-lang/WangShot`을 붙이세요.

---

## 1. 프로젝트 개요

교재·문서 집필용 스크린샷 프로그램입니다. 오픈소스 [Greenshot](https://github.com/greenshot/greenshot)(GPL-3.0)을 기반으로 한국어 UI와 교재 작성 특화 기능을 더했습니다.

**주요 기능**
- PrintScreen으로 창·대화상자·사각형 영역 캡처 (창 위 클릭 = 창, 드래그 = 영역)
- 캡처 후 에디터 자동 열기 + 지정 폴더에 번호 순 자동 저장 (`001.png`, `002.png` …)
- 파일 접두어(장·절) 지정, 바꾸면 번호가 001부터 다시 시작
- **스크롤 캡처** (트레이 메뉴 → 마우스 아래 창): 자동 스크롤·이어붙이기, 고정 머리글/바닥글 처리, Esc 중단
- 리본 메뉴 에디터: 도형·화살표·텍스트·말풍선·형광펜·이모지·번호·클릭 표시
- **강조 도구**: 스포트라이트, 돋보기 렌즈, 클릭 표시
- **스마트 가이드·정렬·복제**, Alt+드래그 복제, 방향키 1px/Shift 10px 이동
- **가리기**: 픽셀화·블러·단색 채우기 + **민감정보 자동**(OCR로 전화번호·이메일·주민등록번호·카드번호 탐지)
- **Smart Move**: Ctrl+Shift+드래그 시 원래 위치 배경을 주변 텍스처로 인페인팅
- **컨텍스트 탭**: 텍스트 편집 중 '서식' 탭 자동 표시, **KeyTips**(Alt) 오버레이
- 개체 그룹화/해제 (`Ctrl+Alt+G` / `Ctrl+Shift+G`), PDF 저장·플러그인 PDF, 최근 캡처 사이드바

---

## 2. 현재 릴리스 상태

### v1.5.7 (Latest)
- 태그: `v1.5.7` — 커밋 `17dd1d62`
- 배포: 2026-11-20 12:36 UTC, GitHub Actions 실행 `44736266211` (성공, 6분 15초)
- 자산
  | 파일 | 크기 |
  |---|---|
  | `WangShot-1.5.7-setup.exe` | 15,152,921 bytes (≈14.5 MB) |
  | `WangShot-v1.5.7-win-x64.zip` | 14,116,453 bytes (≈13.5 MB) |

### 최근 릴리스 이력
| 버전 | 날짜 | 비고 |
|---|---|---|
| v1.5.7 | 2026-11-20 | 전체 화면 복귀, 민감정보 자동 가리기, 스크롤 캡처 개선, PDF 플러그인 |
| v1.5.6 | 2026-11-19 | 기능별 리본 재배치, 개체 그룹/해제 정비 |
| v1.5.5 | 2026-11-19 | 왕캡 이름·편집기 리본 정비 |
| v1.5.4 | 2026-11-18 | 왕샷 아이콘 적용·크기 조정 |
| v1.5.3 | 2026-11-18 | 텍스트 도구 정수 변환 오류 수정 |
| v1.5.2 | 2026-11-18 | 버전 동기화 |
| v1.5.1 | 2026-11-18 | 편집기가 열리지 않던 치명 버그 수정 |
| v1.5.0 | 2026-11-18 | Smart Move·컨텍스트 탭·KeyTips (**편집기 미실행 버그 있음, 사용 금지**) |

---

## 3. v1.5.7 변경 내용과 검증 상태

### 변경 내용
1. **전체 화면 복귀** — F11/'전체 화면 종료' 토글과 하위 메뉴 이름 표시 수정
   - `src/Greenshot.Editor/Forms/ImageEditorForm.Ribbon.cs`
   - `src/Greenshot.Editor/Controls/ToolStripDropButton.cs`
   - `src/Greenshot.Tests/Editor/EditorConstructionTests.cs`
2. **스크롤 캡처 개선** — 휠 단위를 1/120 노치(최소 20)로 세분화, 이어붙이기 실패 시 되돌린 뒤 절반 단계로 재시도
   - `src/Greenshot/Capturing/ScrollCapture.cs`, `ViewMatch.cs`
3. **민감정보 자동 가리기** — 주석 탭 → 가리기 → `민감정보 자동`
   - `src/Greenshot.Editor/Forms/ImageEditorForm.Sensitive.cs`
   - `src/Greenshot.Editor/Helpers/SensitiveInfoMatcher.cs`
   - OCR은 Windows 10/11 내장 엔진(`src/Greenshot/Native/Win10OcrProvider.cs`, 시작 시 `GreenshotShell`에서 `IOcrProvider` 등록)
4. **리본 PDF 저장** — PDF 플러그인(용지·여백·배율) 사용, 실패 시 기존 내장 PDF 저장으로 폴백
5. **편집기 스모크 테스트 CI 추가** — `scripts/smoke-editor.ps1`을 릴리스 빌드 뒤에 실행
6. 버전 1.5.7로 상향 — `src/Greenshot/Helpers/WangShotInfo.cs`, `installer/wangshot.iss`

### 검증 상태 (2026-12-10 기준)
| 항목 | 상태 | 근거 |
|---|---|---|
| 관리 코드 Release 빌드 | ✅ | `dotnet build src\Greenshot.Tests\Greenshot.Tests.csproj -c Release` — 경고 0, 오류 0 |
| 편집기 스모크 테스트(로컬) | ✅ | `scripts\smoke-editor.ps1` → `OK: '새 이미지 - 왕캡 이미지 편집기'` |
| 편집기 스모크 테스트(CI) | ✅ | 릴리스 실행 `44736266211`의 Editor smoke test 단계 통과 |
| 편집기 단위 테스트 묶음 | ✅ | 11개 클래스 158개 케이스 통과 (6장 명령) |
| 민감정보 정규식 탐지 | ✅ | `SensitiveInfoMatcherTests` 76개 케이스 통과 |
| GitHub 릴리스/자산 | ✅ | v1.5.7 setup/zip 업로드 확인 |
| 스크롤 캡처 — 실제 큰 창 | ❌ 미검증 | 자동화 불가, 실제 브라우저/문서 창에서 확인 필요 |
| 민감정보 자동 가리기 — 실제 OCR | ❌ 미검증 | 단위 테스트는 가짜 OCR. 실제 Windows OCR 언어팩 환경 확인 필요 |
| PDF 플러그인 저장 결과 | ❌ 미검증 | 용지·여백·배율이 실제 PDF에 반영되는지 눈으로 확인 필요 |
| 설치·업데이트·트레이·혼합 DPI | ❌ 미검증 | 설치 파일 실행/자동 업데이트/다중 모니터 확인 필요 |
| 전체 테스트 스위트 green | ❌ 아님 | 데스크톱 의존 테스트가 멈춤(6장). 과거 기록상 기존 실패 약 18개 |

---

## 4. 저장소·브랜치 상태 (2026-12-10)

- `main`은 `origin/main`과 동일하며 미커밋 변경이 없습니다.
- 마지막 코드 커밋: `17dd1d62` — "Fable 3차 검토 11건 반영…" (v1.5.7 릴리스 기준)
- 열린 기능 브랜치는 없습니다.
- **열린 Dependabot PR 5건** (2026-11-13 생성, GitHub Actions 버전 상향)
  - #2 `actions/github-script` 7 → 9
  - #3 `actions/upload-artifact` 4 → 7
  - #4 `softprops/action-gh-release` 2 → 3
  - #5 `actions/checkout` 4 → 7
  - #6 `microsoft/setup-msbuild` 2 → 3
  - 리뷰 후 일괄 반영 여부를 결정해야 합니다. (릴리스 워크플로가 사용하는 액션이라 CI에서 검증 필요)

### 저장소 밖 참고 파일
`D:\llm\capture` 아래의 `fx.ps1`, `h.ps1`, `probe.ps1`, `fx\`, `cap\`, `gallery*.png`, `release\`는 Greenshot 효과/에디터를 실험하던 산출물이며 **제품 저장소에 포함되지 않습니다.** (`release\`의 오래된 설치 파일은 v1.5.0까지만 있음 — 최신 배포는 GitHub Releases가 기준)

---

## 5. 빌드 환경과 방법

### 5.1 필요한 도구 (CI/정식 빌드)
- Windows 10/11
- **Visual Studio 2026** (Desktop development with C++; MSVC **v145** x64/x86 빌드 도구, Windows 10 SDK)
  - 또는 그에 준하는 MSBuild/Build Tools
- **.NET 10 SDK** (`src/global.json`: `10.0.100`, `rollForward: latestMajor`)
- .NET Framework 4.8 Developer Pack
- **Inno Setup 6** (설치 파일 생성)
- GitHub CLI (`gh`, 릴리스 확인용)

### 5.2 전체 솔루션 빌드 (CI·릴리스와 동일)
```powershell
msbuild src\Greenshot.sln /p:Configuration=Release /t:Rebuild /v:normal
```
결과물: `src\Greenshot\bin\Release\net480\WangShot.exe` (+ `Plugins\`, `Languages\`)

### 5.3 이 PC(2026-12-10)의 제약 — 중요
이 PC에는 **Visual Studio 2022 Build Tools 17.14**(MSBuild 17)와 **.NET 10 SDK 10.0.403**만 있습니다.
- .NET 10 SDK는 **MSBuild 18 이상**을 요구하므로 VS 2022 MSBuild로 전체 솔루션을 빌드하면 `MSB4236`/`MSB8020`(v145 없음)으로 실패합니다.
- 따라서 이 PC에서는 **관리 코드만 `dotnet build`로** 검증하고, 전체 솔루션·설치 파일은 CI에서 검증하는 방식이 현실적입니다.

이 PC에서 확인된 빌드 명령:
```powershell
dotnet build src\Greenshot.Tests\Greenshot.Tests.csproj -c Release -v:minimal
```
- 메인 앱·에디터·플러그인(관리 코드)·테스트가 함께 빌드됩니다.
- C++ `greenshot-proxy`는 이 환경에서 빌드되지 않지만, 위 명령의 관리 코드 빌드에는 영향을 주지 않았습니다.

---

## 6. 테스트

### 6.1 규모
- 테스트 어셈블리에서 디스커버리되는 테스트 케이스: **1,495개** (`Greenshot.Tests.exe -list full` 기준)
- `Greenshot.Tests.Editor` 네임스페이스: **249개**

### 6.2 안정적으로 통과하는 편집기 테스트 묶음 (2026-12-10: 158개 통과)
```powershell
Push-Location src\Greenshot.Tests\bin\Release\net480
.\Greenshot.Tests.exe `
  -class Greenshot.Tests.Editor.EditorTabStateTests `
  -class Greenshot.Tests.Editor.GroupAuditTests `
  -class Greenshot.Tests.Editor.SensitiveInfoMatcherTests `
  -class Greenshot.Tests.Editor.SafeFileWriterTests `
  -class Greenshot.Tests.Editor.AuditRoundThreeTests `
  -class Greenshot.Tests.Editor.GroupContainerTests `
  -class Greenshot.Tests.Editor.EmphasisToolsTests `
  -class Greenshot.Tests.Editor.SurfaceDragTests `
  -class Greenshot.Tests.Editor.FilterContainerTests `
  -class Greenshot.Tests.Editor.ObfuscationStrengthTests `
  -class Greenshot.Tests.Editor.SurfaceInputStateTests
Pop-Location
```

민감정보 탐지만 따로:
```powershell
Push-Location src\Greenshot.Tests\bin\Release\net480
.\Greenshot.Tests.exe -class Greenshot.Tests.Editor.SensitiveInfoMatcherTests   # 76 케이스
Pop-Location
```

### 6.3 주의 — 데스크톱 의존 테스트가 멈춤
`[InteractiveDesktopFact]` 테스트는 세션이 활성·잠금 해제 상태면 실행됩니다. 이 PC에서는 아래 테스트가 **60초 대기 후 타임아웃**되거나 프로세스가 멈추는 것을 확인했습니다. GitHub 호스티드 러너의 테스트 워크플로도 같은 유형의 데스크톱 테스트에서 60분 타임아웃이 반복됩니다.
- `EditorConstructionTests.EditorCanBeConstructedWithAnInitialSurface`
- `EditorStartupTimingTests` 4개 (`Category=Performance`)
- `EditorTabStateTests.GridButton_FollowsTheShownTab`
- `Core.ClipboardTests`의 다수

따라서 **`-namespace Greenshot.Tests.Editor` 전체 실행은 피하세요.** (멈추면 프로세스를 정리)
```powershell
Get-Process testhost,Greenshot.Tests -ErrorAction SilentlyContinue | Stop-Process -Force
```

`EditorCanBeConstructedWithAnInitialSurface`는 단독 실행 시 통과하는 경우가 있지만, 같은 프로세스에서 데스크톱 테스트를 먼저 실행하면 이후 테스트까지 멈출 수 있습니다. 가장 빠른 회귀 확인은 **스모크 테스트**입니다.
```powershell
powershell -ExecutionPolicy Bypass -File scripts\smoke-editor.ps1
```
> 실행 정책 때문에 `& .\scripts\smoke-editor.ps1`은 차단됩니다. `-ExecutionPolicy Bypass -File`로 실행하세요.

### 6.4 `dotnet test` 사용 시
- `dotnet test`는 빌드 중 `testhost`/테스트 DLL 잠금으로 `MSB3021/MSB3027`이 날 수 있습니다. 테스트 프로세스를 정리하고 xUnit 콘솔 러너를 쓰는 편이 안정적입니다.
- `-notrait`는 deprecated이며 `-trait- "Category=Performance"`를 씁니다. 단, 이것만으로는 `InteractiveDesktopFact` 테스트가 제외되지 않습니다.

---

## 7. 릴리스 절차

1. **버전 두 곳을 같은 값으로 올립니다.**
   - `src/Greenshot/Helpers/WangShotInfo.cs` → `Version`
   - `installer/wangshot.iss` → `#define AppVersion`
   - 두 값이 다르면 워크플로가 빌드를 중단합니다.
2. `README.md` / 이 문서에 변경 내용을 반영합니다.
3. 로컬 검증:
   ```powershell
   dotnet build src\Greenshot.Tests\Greenshot.Tests.csproj -c Release
   powershell -ExecutionPolicy Bypass -File scripts\smoke-editor.ps1
   ```
   가능하면 6.2의 편집기 테스트 묶음도 실행합니다.
4. 커밋 후 `main`에 푸시합니다.
   ```powershell
   git push origin main
   ```
5. `.github/workflows/release.yml`이 자동으로 실행됩니다.
   - Release 빌드(MSBuild) → 편집기 스모크 테스트 → 버전 일치 검사 → Inno Setup 설치 파일 → 포터블 ZIP → GitHub Release(`vX.Y.Z`) 생성·자산 업로드
6. 실행 상태 확인:
   ```powershell
   gh run list --repo karanglass24-lang/WangShot --workflow release.yml --limit 5
   gh run watch <run-id> --repo karanglass24-lang/WangShot --exit-status
   ```
7. 릴리스 확인:
   ```powershell
   gh release view vX.Y.Z --repo karanglass24-lang/WangShot
   ```
8. **푸시 직후 수동 `workflow_dispatch`를 하지 마세요.** 같은 ref의 이전 실행이 취소됩니다.

> `.github/**`, `*.md`, `.gitignore` 등은 릴리스 워크플로의 `paths-ignore`라서 문서만 푸시할 때는 릴리스가 생성되지 않습니다.

---

## 8. CI/CD 현재 상태와 이슈

### 8.1 릴리스 워크플로 (`release.yml`) — 정상
- v1.5.7 배포 성공(실행 `44736266211`, 6분 15초).
- 빌드 → 스모크 테스트 → 버전 검사 → 설치 파일 → 포터블 ZIP → 릴리스 순서.
- Node.js 20 deprecation 경고가 있으나 동작에는 영향 없음.

### 8.2 테스트 워크플로 (`tests.yml`) — 사실상 실패/중단 상태
- `main` 푸시마다 실행되지만 최근 실행은 모두 완료되지 못했습니다. 60분 타임아웃으로 cancelled되거나, 다음 푸시의 `concurrency`에 의해 취소되었습니다.
  - 예: `44740807998` (60분 타임아웃), `44736185241` (다음 푸시로 취소), `44486940304` (60분 타임아웃)
- 원인: 호스티드 러너에서도 `[InteractiveDesktopFact]` 테스트가 실행되어 폼 생성/클립보드 테스트가 멈춤.
- 릴리스 파이프라인은 테스트 워크플로와 분리되어 있어 **릴리스 자체는 막히지 않습니다.**
- 권장 수정 (v1.6.0 1순위):
  1. 데스크톱 의존 테스트에 `[Trait("Category", "Desktop")]`을 붙이고 `tests.yml`에서 제외
  2. 또는 `InteractiveDesktopFactAttribute`에서 `CI=true` 환경변수일 때 Skip 처리
  3. 클래스/네임스페이스 단위로 실행 시간 제한을 두고 행 걸린 테스트를 격리

### 8.3 Dependabot — 부분 실패
- **NuGet 업데이트 작업 실패** (`45930096197`, `47253802443` 등)
  - 원인: `src/Directory.Build.targets`가 `msbuildtasks/1.5.0.235/tools/MSBuild.Community.Tasks.Targets`를 import하는데, Linux Dependabot 업데이터에는 해당 경로가 없어 `dependency_file_not_found`.
  - `dependabot.yml` 주석대로 NuGet은 best-effort이며, 이 실패가 빌드/릴리스에 영향을 주지는 않습니다.
- GitHub Actions PR 5건은 4장 참고.

---

## 9. 주요 파일 구조

```
D:\llm\capture\greenshot\
├── src\
│   ├── Greenshot\                         # 메인 앱 (캡처, 트레이, 설정, 업데이터)
│   │   ├── Helpers\WangShotInfo.cs        # 버전·저장소 정보
│   │   ├── Capturing\ScrollCapture.cs     # 스크롤 캡처
│   │   ├── Capturing\ViewMatch.cs         # 스크롤 이어붙이기 정합
│   │   └── Native\Win10OcrProvider.cs     # Windows 내장 OCR
│   ├── Greenshot.Editor\                  # 리본 에디터
│   │   ├── Controls\EditorRibbon.cs       # 리본, KeyTips
│   │   ├── Controls\ToolStripDropButton.cs
│   │   ├── Drawing\Surface.cs             # 캔버스, Smart Move, OCR 연동
│   │   ├── Drawing\GroupContainer.cs      # 그룹
│   │   ├── Forms\ImageEditorForm*.cs      # 에디터 폼/리본/민감정보
│   │   ├── Helpers\SensitiveInfoMatcher.cs
│   │   └── Helpers\SafeFileWriter.cs
│   ├── Greenshot.Base\                    # 공용 기반
│   ├── Greenshot.Plugin.*\                # PDF, Office, Zxing 등
│   ├── Greenshot.Tests\                   # xUnit 테스트
│   │   ├── InteractiveDesktopFactAttribute.cs
│   │   └── Editor\                        # 편집기 테스트 249개
│   └── global.json                        # .NET 10 SDK
├── installer\wangshot.iss                 # Inno Setup 설치 스크립트
├── scripts\smoke-editor.ps1               # 편집기 실행 스모크 테스트
├── tools\build-runner\                    # 로컬 반복 빌드/테스트 러너
├── .github\workflows\release.yml          # 릴리스 CI
├── .github\workflows\tests.yml            # 테스트 CI (현재 타임아웃)
└── HANDOVER.md                            # 이 문서
```

---

## 10. 알려진 이슈와 재발 방지

### 10.1 폼 생성자에서 `_surface` 접근 금지 (v1.5.0 치명 버그)
- `ImageEditorForm.Initialize()`가 `AddTab()`보다 먼저 실행되어 생성자 시점의 `_surface`는 `null`입니다.
- 리본/툴바 구성 코드는 `_surface`/`SelectedTab`에 의존하면 안 됩니다.
- 표면 의존 바인딩은 `BindFieldControls()`(표면 연결 시 호출)에서 수행하세요.
- 회귀 확인: `scripts\smoke-editor.ps1` 또는 `WangShot.exe --editor`.

### 10.2 데스크톱 의존 테스트 행
- `[InteractiveDesktopFact]` 테스트는 CI/원격 세션에서 멈출 수 있습니다.
- 전체 네임스페이스 실행 대신 6.2의 클래스 묶음을 사용하세요.
- CI 안정화는 v1.6.0 1순위 작업입니다.

### 10.3 Smart Move 인페인팅 품질
- 현재 단순 반복 경계 채우기(3회)로 복잡한 텍스처/그라데이션에서 부자연스러울 수 있습니다.
- 개선 방향: PatchMatch, 텍스처 합성, OpenCV inpaint 연동.

### 10.4 민감정보 자동 가리기 — 탐지/OCR 한계
- 정규식은 오탐을 줄이기 위해 카드 접두사·Luhn·주민번호 생년월일·체크디지트를 검사하지만, **100% 탐지를 보장하지 않습니다.**
- OCR 품질은 Windows OCR 언어팩과 이미지 해상도에 좌우됩니다. 결과를 사용자에게 "놓친 곳이 없는지 확인"하도록 안내하는 현재 UI 문구를 유지하세요.
- 실제 OCR 연동은 아직 실환경 검증이 필요합니다.

### 10.5 그룹 Move/Flip 테스트
- 테스트 환경의 좌표 변환 문제로 일부 케이스가 제한적입니다.
- 개선 방향: CoordinateMapper 모킹 또는 통합 테스트.

### 10.6 KeyTip 문자 충돌
- 자동 할당 시 같은 첫 글자가 많으면 두 번째 글자/숫자로 대체합니다.
- 수동 키 매핑 UI 또는 더 나은 할당 알고리즘은 미구현입니다.

### 10.7 자동 생성 태그 누적
- v1.3.x~v1.4.x 연속 빌드 태그가 400개 이상 누적된 이력이 있습니다.
- 새 릴리스 워크플로는 `main`/`release/*` 푸시에서만 동작하지만, 태그 정리 정책은 별도로 필요합니다.

### 10.8 `gh` 기본 저장소 혼동
- 이 저장소에는 `origin`(WangShot)과 `upstream`(greenshot)이 모두 있습니다.
- `gh release list` / `gh run list` / `gh workflow run`에는 항상 `-R karanglass24-lang/WangShot`을 지정하세요.

---

## 11. 다음 담당자가 먼저 확인할 것 (미검증 항목)

1. **실제 OCR로 민감정보 자동 가리기**: 전화번호·이메일·주민번호·카드번호가 있는 스크린샷으로 실행 → 상자 위치/개수 확인, Ctrl+Z 되돌리기 확인
2. **스크롤 캡처**: 긴 브라우저/PDF/문서 창에서 머리글·바닥글 고정 여부와 이음새 확인, Esc 중단 확인
3. **PDF 저장**: 리본 PDF 저장 → 용지·여백·배율이 반영되는지, 플러그인 실패 시 내장 저장으로 폴백되는지
4. **설치/업데이트**: `WangShot-1.5.7-setup.exe` 설치 → 트레이 실행 → 이전 버전에서 인앱 업데이트 → 데이터/설정 유지
5. **혼합 DPI/다중 모니터**: 캡처 좌표와 에디터 표시가 어긋나지 않는지
6. **CI 테스트 안정화**: 8.2의 권장 수정 적용 후 `tests.yml` green 확인

---

## 12. 로드맵 (v1.6.0 후보)

| 우선순위 | 항목 | 예상 노력 | 효과 |
|---|---|---|---|
| **1** | **CI 테스트 안정화** — 데스크톱 의존 테스트 분리/스킵, `tests.yml` green | 낮음 | ★★★ 개발 신뢰도 |
| **2** | 민감정보 자동 감지 실환경 검증 + 탐지 정확도 개선 | 중간 | ★★★ 보안/교재 작성 |
| **3** | Smart Move 인페인팅 품질 향상 (텍스처 합성) | 높음 | ★★★ Snagit 경쟁력 |
| **4** | 에디터 시작 속도 최적화 | 낮~중간 | ★★ 쾌적함 |
| **5** | 다국어 지원 확대 (영어 UI 옵션) | 낮음 | ★★ 접근성 |
| **6** | 플러그인 시스템 고도화 | 높음 | ★★ 확장성 |

---

## 13. 개발 환경·연락처

- **IDE**: Visual Studio 2026 권장 (전체 솔루션/설치 파일 빌드). VS Code + C# Dev Kit도 가능하나 C++ 프록시 빌드는 MSBuild 필요.
- **.NET**: .NET Framework 4.8 (앱), .NET 10 SDK (MCP/빌드)
- **플랫폼**: Windows 10/11 (OCR은 Windows 내장 엔진 사용)
- **필수 도구**: Inno Setup 6, GitHub CLI
- **저장소**: https://github.com/karanglass24-lang/WangShot
- **이슈**: https://github.com/karanglass24-lang/WangShot/issues
- **릴리스**: https://github.com/karanglass24-lang/WangShot/releases
- **제작**: 왕두목 · [두목넷 dumok.net](https://dumok.net)

---

## 14. 새 담당자 빠른 시작 체크리스트

1. 저장소 클론 및 `main` 최신화
   ```powershell
   git clone https://github.com/karanglass24-lang/WangShot.git
   cd WangShot
   git log --oneline -5
   ```
2. 관리 코드 빌드 (이 PC 기준)
   ```powershell
   dotnet build src\Greenshot.Tests\Greenshot.Tests.csproj -c Release
   ```
3. 편집기 스모크 테스트
   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts\smoke-editor.ps1
   ```
4. 편집기 테스트 묶음 실행 (6.2)
5. 코드 변경 시 체크리스트
   - [ ] `WangShotInfo.Version`과 `installer/wangshot.iss`의 `AppVersion` 동기화
   - [ ] `README.md` / `HANDOVER.md` 갱신
   - [ ] 관련 테스트 추가·수정
   - [ ] `WangShot.exe --editor` / 스모크 테스트로 조용한 생성자 예외 방지
   - [ ] `dotnet build` + 편집기 테스트 통과
   - [ ] 커밋 → `main` 푸시 → 릴리스 워크플로 확인
   - [ ] 릴리스 노트·자산 확인

---

## 부록. 과거 이력 요약 (v1.5.0~v1.5.6)

- **v1.5.0**: Smart Move(내용 인식 이동), 컨텍스트 서식 탭, KeyTips 추가. 그러나 `CreateFormatTab()`이 폼 생성자에서 `_surface`에 접근해 `NullReferenceException` → **에디터가 전혀 열리지 않는 치명 버그**.
- **v1.5.1**: 위 버그 수정. `CreateFormatTab()`은 UI 생성만, 표면 바인딩은 `BindFormatFieldControls()`로 분리. `TextContainer.IsEditing` 추가. 이 버그의 교훈은 10.1 참고.
- **v1.5.2~v1.5.3**: 버전 동기화, 텍스트 도구 정수 변환 오류 수정.
- **v1.5.4**: 왕샷 아이콘 적용·크기 조정.
- **v1.5.5**: 왕캡 이름과 편집기 리본 정비.
- **v1.5.6**: 기능별 리본 재배치(스크롤 캡처→파일, 여백/회전→편집, 개체 복사/서식→개체, 화면 중앙→보기, PDF/복사→내보내기), 그룹/해제/병합 정비, Smart Move 실행 취소·OCR 텍스트 복사·PDF RGB/DPI·그리드·F11·개체 크기/여백·아이콘 등 이전 검수 지적 수정. 배포 전 관련 선택 테스트 57개 통과.
- **v1.5.7**: 3장 참고. 전체 화면 복귀·민감정보 자동 가리기·스크롤 캡처·PDF 플러그인·스모크 테스트 CI.

> 과거 문서에 있던 v1.5.1 시절의 테스트 실패 원인·설치 동작에 대한 단정은 재검증 없이 최신 근거로 사용하지 마세요.

---

**문서 끝**
마지막 업데이트: 2026-12-10
기준 릴리스: v1.5.7 (커밋 `17dd1d62`)
