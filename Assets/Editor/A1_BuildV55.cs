// A1_BuildV55.cs
// Menue:  Assets > AED Build V55   (laeuft einmalig auch von selbst)
//
// V54 hat den Hintergrund vergroessert, aber nur nach unten: der Anker
// sass oben, also blieb die Oberkante stehen und der Text stand daraus
// hervor. Hier werden Flaeche und Text sauber mittig gesetzt und der
// Text fuellt die Flaeche mit gleichmaessigem Rand.

using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

public static class A1_BuildV55
{
    const string MENU = "Assets/AED Build V55";

    static readonly Vector2 PANEL_SIZE = new Vector2(1080f, 900f);
    const float PADDING = 55f;

    [InitializeOnLoadMethod]
    static void AutoRunOnce()
    {
        const string KEY = "A1_V55_done";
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
        if (m == null) { Debug.LogError("[V55] A1RunMetrics nicht gefunden."); return; }

        TMP_Text txt = m.panelText;
        if (txt == null) { Debug.LogError("[V55] panelText nicht zugewiesen."); return; }

        Undo.RegisterFullObjectHierarchyUndo(m.gameObject, "Endpanel ausrichten");

        // Die naechste Flaeche oberhalb des Textes mit fester Groesse.
        RectTransform panel = null;
        Transform cur = txt.transform.parent;
        while (cur != null)
        {
            RectTransform rt = cur as RectTransform;
            if (rt != null && cur.GetComponent<Image>() != null &&
                (rt.sizeDelta.x > 1f || rt.sizeDelta.y > 1f))
            { panel = rt; break; }
            cur = cur.parent;
        }

        if (panel == null)
        {
            Debug.LogError("[V55] Keine Panel-Flaeche mit fester Groesse ueber dem Text gefunden.");
            return;
        }

        // Flaeche mittig im Bild, feste Groesse.
        panel.anchorMin = new Vector2(0.5f, 0.5f);
        panel.anchorMax = new Vector2(0.5f, 0.5f);
        panel.pivot     = new Vector2(0.5f, 0.5f);
        panel.anchoredPosition = Vector2.zero;
        panel.sizeDelta = PANEL_SIZE;
        panel.localScale = Vector3.one;
        Debug.Log("[V55] Panel '" + panel.name + "' mittig, " + PANEL_SIZE.ToString("0") + ".");

        // Text fuellt die Flaeche mit gleichem Rand auf allen Seiten.
        RectTransform tr = txt.rectTransform;
        if (txt.transform.IsChildOf(panel))
        {
            tr.anchorMin = Vector2.zero;
            tr.anchorMax = Vector2.one;
            tr.pivot     = new Vector2(0.5f, 0.5f);
            tr.offsetMin = new Vector2(PADDING, PADDING);
            tr.offsetMax = new Vector2(-PADDING, -PADDING);
            Debug.Log("[V55] Text gestreckt, Rand " + PADDING + ".");
        }
        else
        {
            tr.anchorMin = new Vector2(0.5f, 0.5f);
            tr.anchorMax = new Vector2(0.5f, 0.5f);
            tr.pivot     = new Vector2(0.5f, 0.5f);
            tr.anchoredPosition = Vector2.zero;
            tr.sizeDelta = PANEL_SIZE - new Vector2(PADDING * 2f, PADDING * 2f);
            Debug.Log("[V55] Text liegt nicht unter dem Panel - mittig gesetzt.");
        }
        tr.localScale = Vector3.one;

        txt.alignment = TextAlignmentOptions.Center;
        txt.enableWordWrapping = true;
        txt.ForceMeshUpdate();

        EditorUtility.SetDirty(m.gameObject);
        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[V55] Fertig. Szene speichern mit Ctrl+S.");
    }
}
