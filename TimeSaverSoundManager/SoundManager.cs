using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioListener))]
public class SoundManager : MonoBehaviour {
    public static SoundManager Instance;

    public List<Sound> sounds = new List<Sound>();
    [Range(0f, 1f)] public float bgmVolume = 1f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    private readonly List<Sound> _playing = new List<Sound>();

    void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 씬 내 중복 AudioListener 제거 (Unity 6 호환)
        foreach (var listener in FindObjectsByType<AudioListener>(FindObjectsSortMode.None)) {
            if (listener.gameObject != gameObject) Destroy(listener);
        }
    }

    void LateUpdate() {
        double currentDspTime = AudioSettings.dspTime;

        for (int i = _playing.Count - 1; i >= 0; i--) {
            Sound s = _playing[i];

            if (s.source == null) {
                _playing.RemoveAt(i);
                continue;
            }

            // 예약된 재생 시작 시각이 지난 뒤에만 재생 종료 여부 검사
            if (currentDspTime > s.scheduledStartTime + 0.05 && !s.source.isPlaying) {
                Destroy(s.source.gameObject);
                _playing.RemoveAt(i);
                continue;
            }

            // 실시간 볼륨 페이드 보간
            s.currentVolume = Mathf.MoveTowards(s.currentVolume, s.targetVolume, s.fadeSpeed * Time.deltaTime);
            float channelVol = (s.track == SoundTrack.Background) ? bgmVolume : sfxVolume;
            s.source.volume = s.currentVolume * channelVol;
        }
    }

    // 1. 기본 재생 및 정지
    public static void Play(string name, float delay = 0f) {
        Instance?.PlayInternal(name, AudioSettings.dspTime + delay, startMuted: false);
    }

    public static void Stop(string name) {
        if (Instance == null) return;
        foreach (var s in Instance._playing) {
            if (s.name == name && s.source != null) s.source.Stop();
        }
    }

    // 2. [핵심 추가 기능] 멀티 트랙 박자 동기화 재생 및 트랙별 실시간 페이드
    public static void StartSyncedBgmLayers(string baseBgm, string advBgm, string disadvBgm) {
        if (Instance == null) return;
        double syncTime = AudioSettings.dspTime + 0.05; // 0.05초 뒤 오디오 클럭 기준으로 동시 출발 예약
        Instance.PlayInternal(baseBgm, syncTime, startMuted: false);
        Instance.PlayInternal(advBgm, syncTime, startMuted: true);
        Instance.PlayInternal(disadvBgm, syncTime, startMuted: true);
    }

    public static void FadeBgmLayer(string name, float targetVolume, float duration = 1.5f) {
        if (Instance == null) return;
        foreach (var s in Instance._playing) {
            if (s.name == name) {
                s.targetVolume = Mathf.Clamp01(targetVolume);
                s.fadeSpeed = (duration > 0f) ? (1f / duration) : 100f;
            }
        }
    }

    // 내부 오디오 생성 및 예약 재생
    private void PlayInternal(string name, double scheduledDspTime, bool startMuted) {
        Sound template = sounds.Find(x => x.name == name);
        if (template == null || template.clip == null) {
            Debug.LogWarning($"SoundManager: '{name}' 사운드를 찾을 수 없습니다.");
            return;
        }

        GameObject go = new GameObject($"Audio_{name}");
        go.transform.SetParent(transform);
        AudioSource src = go.AddComponent<AudioSource>();
        src.clip = template.clip;
        src.loop = template.loop;

        Sound runtimeSound = new Sound {
            name = template.name,
            clip = template.clip,
            track = template.track,
            loop = template.loop,
            source = src,
            currentVolume = startMuted ? 0f : 1f,
            targetVolume = startMuted ? 0f : 1f,
            scheduledStartTime = scheduledDspTime
        };

        float channelVol = (runtimeSound.track == SoundTrack.Background) ? bgmVolume : sfxVolume;
        src.volume = runtimeSound.currentVolume * channelVol;

        _playing.Add(runtimeSound);
        src.PlayScheduled(scheduledDspTime);
    }
}