# UnitySoundManager (경량화 및 최신화와 일부 기능 추가)

Unity 6 기반 1인 개발 게임에 필요한 소리를 가볍고 안정적으로 출력하기 위해, 
기존의 무거운 오픈소스 사운드 매니저를 경량화 및 최신화하는 데 90% 이상 집중하고, 
이후 게임 분위기를 살려줄 3트랙 박자 동기화 기능을 소소하게 추가한 개조 버전입니다.

* **원본 레퍼런스**: [Mukarillo/UnitySoundManager](https://github.com/Mukarillo/UnitySoundManager)
* **개발 환경**: Unity 6 (6000.x) / C#

---

## 1. 프로젝트 개요 및 개선 배경

기존 `UnitySoundManager`는 커스텀 인스펙터를 통한 직관적인 사운드 관리 기능을 제공하지만, 
2018년 이후 업데이트가 중단되어 Unity 6 환경에서 구형 API 경고가 발생하고 불필요한 레거시 모듈
(`WWW` 스트리밍, 다국어, `Voice`, 3D 추적 등)이 과도하게 포함되어 있었습니다. 

이에 불필요한 파일과 레거시 기능을 전면 제거하여 핵심 C# 스크립트 3개
(`Sound.cs`, `SoundManager.cs`, `TSSoundManagerEditor.cs`)만 남기는 경량화를 수행하고,
Unity 6에서 지원 중단된 레거시 함수들을 최신화 시켰습니다.

---

## 2. 주요 개선 사항

### ① 프로젝트 구조 및 코드 경량화
* **불필요한 기능 대거 삭제**: 원본의 예제 씬, PDF 매뉴얼, 폐기된 URL 스트리밍(WWW), 
쓰지 않는 다국어(Multi-Language) 시스템, Voice 채널, 3D 공간 추적 기능 등을 모조리 제거했습니다.
* 결과적으로 방대했던 프로젝트를 단 3개의 핵심 스크립트(Sound, SoundManager, TSSoundManagerEditor)로 
대폭 압축하여 가독성과 속도를 확보했습니다.

### ② Unity 6 최신화
* **구형 API 교체**: Unity 6에서 지원 중단(Obsolete)된 `FindObjectsOfType`을 `FindObjectsByType`으로 교체했습니다.
* **CS0618 컴파일 경고 해결**: Unity 6(6000.4.1f1)에서 폐기(Deprecated)된 정렬 매개변수(`FindObjectsSortMode.None`)를 
제거하고 최신 오버로드 형태(`FindObjectsByType<AudioListener>()`)로 수정했습니다.

### ③ 추가 기능: 3트랙 박자 동기화 및 페이드
* **박자 오차 없는 3트랙 동시 재생**: 기존의 방식인 Play()는 컴퓨터 사양에 따라 수 밀리초의 오차가 생겨 곡들을 따로 틀면 박자가 조금씩 어긋납니다. 
이를 해결하기 위해 오디오 전용 정밀 시계(dspTime)를 사용해 여러 곡의 첫 박자를 칼같이 맞춰 동시에 재생해두는 방식입니다.
![참고 이미지](image_19.png)

---

## 3. 폴더 및 스크립트 구조

```text
TimeSaverSoundManager/
├── Sound.cs                    # 사운드 클립 정보, 트랙 구분(Background/Effect), 런타임 페이드 및 dspTime 예약 상태 관리
├── SoundManager.cs             # 싱글톤 매니저, 멀티 트랙 동기화 예약 재생(PlayScheduled), 실시간 볼륨 페이드 처리
└── Editor/
    └── TSSoundManagerEditor.cs # 상단 메뉴 생성 및 커스텀 인스펙터 UI 제공
