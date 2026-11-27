using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;

[RequireComponent(typeof(ARTrackedImageManager))]
public class ImageTrackingHandler : MonoBehaviour
{
    [System.Serializable]
    public class TargetData
    {
        public string imageName;      // harus sama dengan nama di Reference Image Library
        public GameObject prefab;     // Alok_Display / Ayam_Display
        [TextArea] public string info; // teks informasi untuk panel
    }

    public List<TargetData> targets;
    public TMP_Text infoText;         // teks di panel informasi (Screen Space UI)

    private ARTrackedImageManager manager;
    private readonly Dictionary<TrackableId, GameObject> spawned = new();

    void Awake() => manager = GetComponent<ARTrackedImageManager>();
    void OnEnable() => manager.trackablesChanged.AddListener(OnChanged);
    void OnDisable() => manager.trackablesChanged.RemoveListener(OnChanged);

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var img in args.added) Spawn(img);
        foreach (var img in args.updated) UpdateState(img);
        foreach (var removed in args.removed) spawned.Remove(removed.Key);
    }

    void Spawn(ARTrackedImage img)
    {
        string name = img.referenceImage.name;
        foreach (var t in targets)
        {
            if (t.imageName != name) continue;

            // Jadikan child dari tracked image
            GameObject go = Instantiate(t.prefab, img.transform);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            spawned[img.trackableId] = go;
            UpdateState(img);
            return;
        }
    }

    void UpdateState(ARTrackedImage img)
    {
        if (!spawned.TryGetValue(img.trackableId, out var go)) return;

        // Objek hanya muncul saat target benar-benar terdeteksi
        bool visible = img.trackingState == TrackingState.Tracking;
        go.SetActive(visible);

        if (visible && infoText != null)
        {
            foreach (var t in targets)
                if (t.imageName == img.referenceImage.name)
                    infoText.text = t.info;
        }
    }
}