// A1_BuildV53.cs
// Menue:  Assets > AED Build V53   (laeuft einmalig auch von selbst)
//
// Setzt die Versionskennung in der Szene auf v5.
//
// Der Standardwert im Code genuegt nicht: Unity behaelt den in der Szene
// gespeicherten Wert, und der stand noch auf v4. Wird das uebersehen,
// landen alle v5-Durchlaeufe als v4 in der Tabelle und die Zyklen sind
// nicht mehr zu trennen.

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class A1_BuildV53
{
    const string MENU = "Assets/AED Build V53";
    const string VERSION = "v5";

    [InitializeOnLoadMethod]
    static void AutoRunOnce()
    {
        const string KEY = "A1_V53_done";
        if (EditorPrefs.GetBool(KEY, false)) return;

        EditorApplication.delayCall += () =>
        {
            if (EditorPrefs.GetBool(KEY, false)) return;
            EditorPrefs.SetBool(KEY, true);
            Build();
        };
    }

    [MenuItem(MENU, false, 7)]
    public static void Build()
    {
        A1RunMetrics m = null;
        foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (!t.gameObject.scene.IsValid() || !t.gameObject.scene.isLoaded) continue;
            A1RunMetrics found = t.GetComponent<A1RunMetrics>();
            if (found != null) { m = found; break; }
        }

        if (m == null) { Debug.LogError("[V53] A1RunMetrics nicht in der Szene gefunden."); return; }

        Undo.RecordObject(m, "Version setzen");
        string before = m.version;
        m.version = VERSION;
        EditorUtility.SetDirty(m);

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[V53] Version in der Szene: '" + before + "' -> '" + VERSION +
                  "'. Szene speichern mit Ctrl+S, dann bauen.");
    }
}
