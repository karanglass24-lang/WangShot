# 왕캡 개선·신규 기능 검수 목록

기준: 왕캡 v1.5.7, 로컬 `main` 기준 커밋 `c382767f`. GPT‑6.2 Astra가 `HANDOVER.md`, `README.md`, 코드와 CI 설정을 읽고 검수했다. 아래 근거는 정적 검토 결과이며, 앱 실행·설치·CI 재실행 결과는 포함하지 않는다.

## 기존 기능 개선

| 우선순위 | 작업 | 근거 및 완료 기준 |
|---|---|---|
| P0 | CI 데스크톱 테스트 분리 | `.github/workflows/tests.yml`, `src/Greenshot.Tests/InteractiveDesktopFactAttribute.cs`: 일반 러너에서도 데스크톱 테스트가 실행될 수 있다. 과거 타임아웃의 원인인지는 별도 확인한다. 비대화형 CI가 연속 두 번 완료되고 TRX가 업로드되며, 데스크톱 테스트는 별도로 결과를 남기면 완료. |
| P0 | 민감정보 가리기 실검증 및 범위 안내 | `src/Greenshot/Native/Win10OcrProvider.cs`, `src/Greenshot.Editor/Forms/ImageEditorForm.Sensitive.cs`: OCR 입력은 배경 이미지이며 편집기에서 추가한 주석은 제외된다. 합성 이미지로 전화번호·이메일·주민번호·카드번호의 누락·오탐, 가리기 위치, PNG 출력, Ctrl+Z를 확인한다. 주석 제외를 유지하면 UI에 범위를 명시한다. |
| P1 | 스크롤 캡처 이어붙이기 | `src/Greenshot/Capturing/ScrollCapture.cs`: 원위치 복구 화면이 일치하지 않아도 계속하는 경로가 있다. 번호가 붙은 긴 브라우저·PDF·문서에서 행 누락·중복, 고정 머리글·바닥글, Esc 중단, 혼합 DPI 경계를 확인한다. |
| P1 | Smart Move 중앙부 복원 | `src/Greenshot.Editor/Drawing/Surface.cs`: 경계에서 3픽셀보다 깊은 내부는 현재 채우기 루프에서 갱신되지 않는다. 단색·그라데이션·반복 무늬에서 중앙 잔상이 사라지고 한 번의 실행 취소로 복구되면 완료. |
| P1 | PDF 내보내기 검증 | `src/Greenshot.Editor/Forms/ImageEditorForm.Ribbon.cs`: 플러그인 저장과 내장 저장 대체 경로가 있다. 실제 PDF에서 용지·여백·배율을 확인하고 플러그인을 쓰지 못해도 파일이 열리는지 검증한다. |
| P1 | 설치·인앱 업데이트 검증 | `installer/wangshot.iss`, `src/Greenshot/Helpers/UpdateService.cs`: 이전 버전에서 업데이트한 뒤 트레이 캡처, 저장 폴더·접두어 유지, 다음 순번 파일 생성을 확인한다. |
| P1 | 의존성 감사 경고 재검토 | `src/Directory.Build.props`, `README.md`: ImageSharp 감사 경고 5건을 억제하고 있다. .NET Framework 4.8 호환 패치를 조사하고, 교체 가능하면 이미지 입출력 회귀 확인 후 억제를 제거한다. |
| P2 | 편집기 시작 시간 측정 | `src/Greenshot.Tests/Editor/EditorStartupTimingTests.cs`: 동일 PC에서 첫 실행·재실행 각각의 최초 표시 시간 중앙값과 상위 95% 값을 기록한 뒤 병목 개선 여부를 판단한다. |
| P2 | 이미지 밖 편집 동작 문서 정리 | `README.md`, `src/Greenshot.Editor/Drawing/Surface.cs`: 캔버스 확장과 그리기 중단 설명이 함께 있다. 도구별로 안에서 밖으로 드래그하거나 밖에서 시작하는 동작을 확인해 설명을 정리한다. |

## 신규 기능 후보

| 우선순위 | 후보 | 완료 기준 |
|---|---|---|
| P1 | 민감정보 후보 검토 후 적용 | 적용 전 위치와 개수를 표시하고 개별 후보를 제외할 수 있다. 취소 시 변경이 없고, 적용 후 한 번에 되돌릴 수 있다. |
| P2 | 최근 캡처의 장·절 접두어 필터 | `src/Greenshot/Views/RecentCapturesWindow.xaml`에 접두어 필터를 추가해 서로 다른 장의 `001` 파일을 구분한다. 필터 해제 시 전체 목록 및 접두어 없는 파일에 접근할 수 있다. |
| P2 | 왕캡 전용 화면 영어 지원 | 기존 영어 리소스를 활용해 최근 캡처와 민감정보 가리기 화면의 명령·상태·오류를 번역한다. 한국어 설정에서는 기존 안내를 유지한다. |
| P3 | PDF 저장 방식 표시 | 저장 후 플러그인 설정을 적용했는지 내장 저장으로 대체했는지 표시한다. 두 경로 모두 실제 PDF로 확인한다. |

## 적용 및 검증 현황

- 최근 캡처 창과 민감정보 가리기 명령·검토창·상태 메시지에 앱의 영어 설정을 반영했다. 영어·한국어 화면을 직접 비교하는 검증은 남아 있다.
- `EditorStartupTimingTests.ColdAndWarmEditor`를 단독 실행했다. 같은 프로세스에서 첫 화면은 12.613초, 후속 화면은 3.573초와 3.756초였다. 첫 실행 표본은 하나뿐이며, 반복 측정 전에는 p95나 개선 폭을 추정하지 않는다. 첫 표본에서는 생성자의 이벤트 처리와 창 배치 구간이 가장 길었다.
- NuGet의 ImageSharp 2.1 계열 최신 공개판은 현재 사용 중인 2.1.13이다. 기존 공지에 명시된 수정 계열은 .NET Framework 4.8 대상의 직접 교체 후보가 아니므로 패키지와 감사 설정을 유지한다. 호환되는 수정판이나 프레임워크 전환이 가능해지면 다시 확인한다.
- 내장 PDF 회귀 테스트는 DPI 기반 페이지 크기와 무손실 RGB 출력을 검사한다. 플러그인 용지·여백·배율은 별도 확인 대상이다.
- 실제 Windows OCR, 스크롤 이어붙이기·혼합 DPI, 플러그인 PDF 출력, 설치·업데이트, 도구별 캔버스 동작 및 GitHub CI 연속 실행은 아직 검증하지 않았다.
