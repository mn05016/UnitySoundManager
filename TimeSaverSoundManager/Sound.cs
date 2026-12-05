using System;
using UnityEngine;

public enum SoundTrack { Background, Effect }

// MonoBehaviour상속 안받은 클래스 객체의 값도 인스펙터에 표시하려면 [Serializable] 붙여야하는듯.
[Serializable] 
public class Sound {
    public string name;
    public AudioClip clip;
    public SoundTrack track; // 위에 사운드 트랙 enum으로 선택지목록 두개 만든걸 써서 만듬
    public bool loop;

    // 게임 실행중 볼륨 조절용 값들(NonSerialized 붙이면 이번엔 인스펙터에 안보이는 변수도 넣을 수 있는듯.)
    [NonSerialized] public AudioSource source; // 재생중인 오디오 소스
    [NonSerialized] public float currentVolume = 1f; // 지금 볼륨
    [NonSerialized] public float targetVolume = 1f; // 바꿀 볼륨 
    [NonSerialized] public float fadeSpeed = 0f; // 볼륨 변화 속도
    [NonSerialized] public double scheduledStartTime = 0; // 예약 재생 시작 시각 (dspTime) + 12_1일 추가함.
}