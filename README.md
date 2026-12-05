# UnitySoundManager (Lightweight & Dynamic BGM Layering for Unity 6)

Unity 6 기반 3D 턴제 카드 배틀 게임(**Three Turn Battle**)에 적용하기 위해 기존 오픈소스 사운드 매니저를 3개의 핵심 스크립트로 경량화·최신화하고, **다중 트랙 박자 동기화 및 실시간 동적 BGM 페이드 기능**을 추가한 커스텀 오디오 시스템입니다.

* **원본 레퍼런스**: [Mukarillo/UnitySoundManager](https://github.com/Mukarillo/UnitySoundManager)
* **개발 환경**: Unity 6 (6000.x) / C#

---

## 1. 프로젝트 개요 및 개선 배경

기존 `UnitySoundManager`는 커스텀 인스펙터를 통한 직관적인 사운드 관리 기능을 제공하지만, 2018년 이후 업데이트가 중단되어 Unity 6 환경에서 구형 API 경고가 발생하고 불필요한 레거시 모듈(`WWW` 스트리밍, 다국어, `Voice`, 3D 추적 등)이 과도하게 포함되어 있었습니다. 
또한 단일 BGM 재생만 지원하여 전투 상황(유리·불리)에 맞춰 여러 악기 트랙을 실시간으로 전환하는 동적 연출이 불가능했습니다.

이에 불필요한 파일과 레거시 기능을 전면 제거하여 **핵심 C# 스크립트 3개(`Sound.cs`, `SoundManager.cs`, `TSSoundManagerEditor.cs`)**만 남기는 경량화를 수행하고, 오디오 하드웨어 클럭 기반의 멀티 트랙 동기화 레이어링 기능을 구현했습니다.

---

## 2. 주요 개선 사항 (Before & After)

### ① 프로젝트 구조 및 코드 경량화
* **불필요 리소스 및 레거시 모듈 제거**: 원본의 예제 씬(`Example`), PDF 매뉴얼, 폐기된 `WWW` URL 스트리밍, 다국어(`Multi-Language`), `Voice` 채널, 3D 공간 추적 기능을 모두 삭제하고 **BGM·SFX 2트랙 중심**으로 단순화했습니다.
* **데이터 구조 개선**: `ScriptableObject` 기반 구조를 직렬화된 일반 C# 클래스(`Sound`)로 변경해 런타임 원본 에셋 데이터 오염 버그를 방지하고, 인스펙터 UI(`TSSoundManagerEditor.cs`)를 간결하게 재구성했습니다.

### ② Unity 6 최신화 및 프레임 독립적 페이드
* **구형 API 교체**: Unity 6에서 지원 중단(Obsolete)된 `FindObjectsOfType`을 `FindObjectsByType`으로 교체했습니다.
* **프레임 독립 볼륨 보간**: 기존 수동 `Project FPS` 카운터 방식 대신 `Time.deltaTime`과 `Mathf.MoveTowards` 기반 보간을 적용해 프레임 드랍 시에도 일정한 페이드 속도를 유지합니다.

### ③ 핵심 추가 기능: 멀티 트랙 박자 동기화 및 동적 페이드
* **박자 오차 없는 3트랙 동시 재생 (`StartSyncedBgmLayers`)**: 일반 `Play()` 호출 시 발생하는 프레임 지연 오차를 해결하기 위해 `AudioSettings.dspTime`과 `AudioSource.PlayScheduled()`를 적용했습니다. 3개의 악기 트랙(기본·유리·불리)을 오디오 하드웨어 클럭 기준으로 정확히 동시에 루프 재생합니다.
* **트랙별 실시간 볼륨 페이드 (`FadeBgmLayer`)**: 동시 루프 중인 트랙 중 전투 유불리에 맞는 트랙의 목표 볼륨만 실시간으로 조절해 자연스러운 크로스페이드 전환을 구현했습니다.

---

## 3. 폴더 및 스크립트 구조

```text
TimeSaverSoundManager/
├── Sound.cs                    # 사운드 클립 정보, 트랙 구분(Background/Effect), 런타임 페이드 및 dspTime 예약 상태 관리
├── SoundManager.cs             # 싱글톤 매니저, 멀티 트랙 동기화 예약 재생(PlayScheduled), 실시간 볼륨 페이드 처리
└── Editor/
    └── TSSoundManagerEditor.cs # 상단 메뉴 생성 및 커스텀 인스펙터 UI 제공
