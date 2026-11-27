using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;

public class DebugStatus : MonoBehaviour
{
    public ARTrackedImageManager manager;
    public TMP_Text statusText;

    void Update()
    {
        string s = "Session: " + ARSession.state + "\n";
        s += "Manager aktif: " + manager.enabled + "\n";
        s += "Library: " + (manager.referenceLibrary != null ? manager.referenceLibrary.count + " gambar" : "KOSONG") + "\n";
        s += "Terdeteksi: " + manager.trackables.count + "\n";
        foreach (var t in manager.trackables)
            s += "- " + t.referenceImage.name + " : " + t.trackingState + "\n";
        statusText.text = s;
    }
}