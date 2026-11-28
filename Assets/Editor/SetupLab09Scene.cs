using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class SetupLab09Scene
{
    private static readonly string[] PlanetOrder =
    {
        "Sun", "Mercury", "Venus", "Earth", "Mars", "Jupiter", "Saturn", "Uranus", "Neptune"
    };

    [MenuItem("Lab 09/Configurar Planetas y Botones")]
    public static void ConfigureScene()
    {
        var imageTargetObj = GameObject.Find("ImageTarget");
        if (imageTargetObj == null)
        {
            EditorUtility.DisplayDialog("Lab 09", "No se encontró el objeto 'ImageTarget' en la escena.", "OK");
            return;
        }

        var multiTarget = imageTargetObj.GetComponent<MultiTargetVuforia>();
        if (multiTarget == null)
        {
            multiTarget = Undo.AddComponent<MultiTargetVuforia>(imageTargetObj);
        }

        // Asegurar los 9 prefabs como hijos de ImageTarget en orden
        GameObject earthObj = null;
        foreach (string planetName in PlanetOrder)
        {
            Transform existing = imageTargetObj.transform.Find(planetName);
            GameObject planetObj;
            if (existing != null)
            {
                planetObj = existing.gameObject;
            }
            else
            {
                string prefabPath = $"Assets/Solar System/Prefabs/{planetName}.prefab";
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null)
                {
                    Debug.LogWarning($"No se encontró el prefab: {prefabPath}");
                    continue;
                }
                planetObj = (GameObject)PrefabUtility.InstantiatePrefab(prefab, imageTargetObj.transform);
                Undo.RegisterCreatedObjectUndo(planetObj, $"Add {planetName}");
            }

            Undo.RecordObject(planetObj.transform, "Set Planet Y");
            Vector3 pos = planetObj.transform.localPosition;
            pos.y = 0.08f;
            planetObj.transform.localPosition = pos;

            bool isEarth = planetName == "Earth";
            planetObj.SetActive(isEarth);
            if (isEarth)
            {
                earthObj = planetObj;
            }
        }

        if (earthObj != null)
        {
            var so = new SerializedObject(multiTarget);
            so.FindProperty("startModel").objectReferenceValue = earthObj;
            so.ApplyModifiedProperties();
        }

        // Configurar botones Previo y Siguiente
        ConfigureButton("Previo", "ButtonPrevio", new Vector2(-250f, 200f), "Previo", multiTarget, -1);
        ConfigureButton("Siguiente", "ButtonSiguiente", new Vector2(250f, 200f), "Siguiente", multiTarget, 1);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Lab 09", "¡Listo! Planetas, Start Model (Earth) y botones configurados. Guarda la escena (Ctrl+S).", "OK");
    }

    private static void ConfigureButton(
        string currentName,
        string targetName,
        Vector2 anchoredPos,
        string label,
        MultiTargetVuforia targetScript,
        int arg)
    {
        GameObject btnObj = GameObject.Find(currentName) ?? GameObject.Find(targetName);
        if (btnObj == null)
        {
            Debug.LogWarning($"No se encontró el botón '{currentName}' ni '{targetName}'.");
            return;
        }

        Undo.RecordObject(btnObj, $"Configure {targetName}");
        btnObj.name = targetName;

        RectTransform rt = btnObj.GetComponent<RectTransform>();
        if (rt != null)
        {
            Undo.RecordObject(rt, "Configure RectTransform");
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(150f, 150f);
            rt.anchoredPosition = anchoredPos;
        }

        TMP_Text tmp = btnObj.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null)
        {
            Undo.RecordObject(tmp, "Configure TMP Text");
            tmp.text = label;
            tmp.fontSize = 25f;
        }
        else
        {
            Text legacyText = btnObj.GetComponentInChildren<Text>(true);
            if (legacyText != null)
            {
                Undo.RecordObject(legacyText, "Configure Legacy Text");
                legacyText.text = label;
                legacyText.fontSize = 25;
            }
        }

        Button btn = btnObj.GetComponent<Button>();
        if (btn != null && targetScript != null)
        {
            Undo.RecordObject(btn, "Configure OnClick");
            for (int i = btn.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            {
                UnityEventTools.RemovePersistentListener(btn.onClick, i);
            }
            UnityEventTools.AddIntPersistentListener(btn.onClick, targetScript.ChangeARModel, arg);
        }
    }
}
