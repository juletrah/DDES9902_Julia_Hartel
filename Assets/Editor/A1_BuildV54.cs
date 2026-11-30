// A1_BuildV54.cs
// Menue:  Assets > AED Build V54   (laeuft einmalig auch von selbst)
//
// Das Endpanel bekommt zwei Zeilen mehr Text als zuvor, der Hintergrund
// blieb aber so gross wie vorher - die letzte Zeile stand darunter im
// Freien. Hintergrund und Textfeld wachsen hier gemeinsam mit.
//
// Die Hoehe wird fest erhoeht und nicht aus dem Text berechnet: zur
// Bearbeitungszeit steht im Feld nur der Platzhalter, nicht der Text,
// den der fertige Durchlauf erzeugt.

using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

public static class A1_BuildV54
{
    const string MENU = "Assets/AED Build V54";

    const float EXTRA_HEIGHT = 170f;
    const float EXTRA_WIDTH  = 80f;

    [InitializeOnLoadMethod]
    static void AutoRunOnce()
    {
        const string KEY = "A1_V54_done";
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
            A1RunMetrics f = t.GetComponent<A1RunMetrics>();
            if (f != null) { m = f; break; }
        }
        if (m == null) { Debug.LogError("[V54] A1RunMetrics nicht gefunden."); return; }

        TMP_Text txt = m.panelText;
        if (txt == null) { Debug.LogError("[V54] A1RunMetrics.panelText ist nicht zugewiesen."); return; }

        Undo.RegisterFullObjectHierarchyUndo(m.gameObject, "Endpanel vergroessern");

        // Was haengt wo? Hilft beim Nachvollziehen, falls es nicht passt.
        string kette = txt.name;
        Transform p = txt.transform.parent;
        while (p != null) { kette = p.name + " > " + kette; p = p.parent; }
        Debug.Log("[V54] Textfeld sitzt unter: " + kette);

        // Textfeld selbst
        RectTransform tr = txt.rectTransform;
        Vector2 ts = tr.sizeDelta;
        tr.sizeDelta = new Vector2(ts.x + EXTRA_WIDTH, ts.y + EXTRA_HEIGHT);
        Debug.Log("[V54] Textfeld " + ts.ToString("0") + " -> " + tr.sizeDelta.ToString("0"));

        // Hintergrundflaechen in der Kette darueber mitwachsen lassen.
        int gewachsen = 0;
        Transform cur = txt.transform.parent;
        while (cur != null && gewachsen < 2)
        {
            Image img = cur.GetComponent<Image>();
            RectTransform rt = cur as RectTransform;
            if (img != null && rt != null)
            {
                Vector2 bs = rt.sizeDelta;
                // Eine gestreckte Flaeche braucht nichts: sie folgt dem Eltern-Rect.
                if (bs.x > 1f || bs.y > 1f)
                {
                    rt.sizeDelta = new Vector2(bs.x + EXTRA_WIDTH, bs.y + EXTRA_HEIGHT);
                    Debug.Log("[V54] Hintergrund '" + cur.name + "' " + bs.ToString("0") +
                              " -> " + rt.sizeDelta.ToString("0"));
                    gewachsen++;
                }
                else Debug.Log("[V54] '" + cur.name + "' ist gestreckt, bleibt unveraendert.");
            }
            cur = cur.parent;
        }

        if (gewachsen == 0)
            Debug.LogWarning("[V54] Keine Hintergrundflaeche mit fester Groesse gefunden - " +
                             "falls der Text weiter uebersteht, sag mir die Namen aus der Kette oben.");

        EditorUtility.SetDirty(m.gameObject);
        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[V54] Fertig. Szene speichern mit Ctrl+S.");
    }
}
