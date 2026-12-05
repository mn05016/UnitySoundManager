using UnityEditor;
using UnityEngine;

// 유니티 인스펙터에서 SoundManager를 선택했을때, 기본 인스펙터가 아닌 하단에 작성할 내용을 대신 보여주기 위해 작성.
[CustomEditor(typeof(SoundManager))]
public class TSSoundManagerEditor : Editor {


    // 지금 유니티 프로젝트에 사운드 메니저 오브젝트 있나 없나 확인하는 로직.
    [MenuItem("Tools/Sound Manager/Create SoundManager")]
    public static void CreateSoundManager() {
        if (FindFirstObjectByType<SoundManager>() != null) {
            Debug.LogWarning("씬에 이미 SoundManager가 존재합니다.");
            return;
        }
        new GameObject("SoundManager").AddComponent<SoundManager>();
    }

    // 인스펙터 커스터마이징 파트.
    public override void OnInspectorGUI() {
        SoundManager manager = (SoundManager)target;
        Undo.RecordObject(manager, "Modify SoundManager");

        // 상단 채널 볼륨 조절.
        EditorGUILayout.LabelField("Channel Volumes", EditorStyles.boldLabel);
        manager.bgmVolume = EditorGUILayout.Slider("BGM Volume", manager.bgmVolume, 0f, 1f);
        manager.sfxVolume = EditorGUILayout.Slider("SFX Volume", manager.sfxVolume, 0f, 1f);

        GUILayout.Space(10);

        // 등록된 사운드 목록
        EditorGUILayout.LabelField($"Registered Sounds ({manager.sounds.Count})", EditorStyles.boldLabel);

        for (int i = 0; i < manager.sounds.Count; i++) {
            Sound s = manager.sounds[i];
            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.BeginHorizontal();
            s.name = EditorGUILayout.TextField("Name", s.name);
            if (GUILayout.Button("X", GUILayout.Width(24))) {
                manager.sounds.RemoveAt(i);
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                break;
            }
            EditorGUILayout.EndHorizontal();

            s.clip = (AudioClip)EditorGUILayout.ObjectField("Audio Clip", s.clip, typeof(AudioClip), false);
            s.track = (SoundTrack)EditorGUILayout.EnumPopup("Track", s.track);
            s.loop = EditorGUILayout.Toggle("Loop", s.loop);

            EditorGUILayout.EndVertical();
        }

        GUILayout.Space(5);

        // 사운드 추가 버튼
        if (GUILayout.Button("+ Add Sound", GUILayout.Height(26))) {
            manager.sounds.Add(new Sound { name = "NewSound" });
        }

        if (GUI.changed) EditorUtility.SetDirty(manager);
    }
}