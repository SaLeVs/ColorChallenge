using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Builds the credits screen inside MenusCanvas/CreditsMenu of the Menu scene, reusing the look of the
// online menu's lobby panel, and creates the CreditsData asset with the project's third-party assets.
// Menu: Tools > Color Challenge > Build Credits Screen. Safe to run again (it rebuilds the panel).
public static class BuildCreditsScreenTool
{
    private const string MenuScenePath = "Assets/Scenes/Menu.unity";
    private const string CreditsDataFolder = "Assets/ScriptableObjects/UI";
    private const string CreditsDataPath = CreditsDataFolder + "/CreditsData.asset";
    private const string PanelName = "CreditsPanel";

    [MenuItem("Tools/Color Challenge/Build Credits Screen")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != MenuScenePath)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            scene = EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);
        }

        Transform canvas = FindInScene(scene, "MenusCanvas");
        Transform creditsRoot = canvas != null ? canvas.Find("CreditsMenu") : null;
        Transform sourcePanel = canvas != null ? canvas.Find("OnlineMenu/LobbiesList") : null;
        MainMenu mainMenu = Object.FindAnyObjectByType<MainMenu>(FindObjectsInactive.Include);

        if (creditsRoot == null || sourcePanel == null || mainMenu == null)
        {
            EditorUtility.DisplayDialog("Credits",
                "Could not find MenusCanvas/CreditsMenu, MenusCanvas/OnlineMenu/LobbiesList or MainMenu in the Menu scene.",
                "OK");
            return;
        }

        CreditsDataSO data = CreateOrLoadCreditsData();

        // Rebuild the panel from a copy of the lobby panel so it matches the rest of the menu.
        Transform oldPanel = creditsRoot.Find(PanelName);
        if (oldPanel != null) Undo.DestroyObjectImmediate(oldPanel.gameObject);

        Vector2 panelSize = ((RectTransform)sourcePanel).rect.size;
        GameObject panel = Object.Instantiate(sourcePanel.gameObject, creditsRoot, false);
        Undo.RegisterCreatedObjectUndo(panel, "Build Credits Screen");
        panel.name = PanelName;
        panel.SetActive(true);

        var panelRect = (RectTransform)panel.transform;
        panelRect.anchorMin = panelRect.anchorMax = panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = panelSize;

        StripGameplayScripts(panel);

        // Title
        TMP_Text title = FindComponent<TMP_Text>(panel.transform, "SessionBackground/Text_Title");
        if (title != null) title.text = "CREDITS";

        // Remove the lobby buttons and make the scroll view fill the list area.
        Transform buttons = panel.transform.Find("Session List/Buttons");
        if (buttons != null) Object.DestroyImmediate(buttons.gameObject);

        ScrollRect scrollRect = FindComponent<ScrollRect>(panel.transform, "Session List/SessionListScrollView");
        if (scrollRect == null) scrollRect = panel.GetComponentInChildren<ScrollRect>(true);
        if (scrollRect == null)
        {
            EditorUtility.DisplayDialog("Credits", "The copied panel has no ScrollRect.", "OK");
            return;
        }

        var scrollViewRect = (RectTransform)scrollRect.transform;
        scrollViewRect.anchorMin = Vector2.zero;
        scrollViewRect.anchorMax = Vector2.one;
        scrollViewRect.offsetMin = Vector2.zero;
        scrollViewRect.offsetMax = Vector2.zero;

        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        if (scrollRect.horizontalScrollbar != null)
        {
            Object.DestroyImmediate(scrollRect.horizontalScrollbar.gameObject);
            scrollRect.horizontalScrollbar = null;
        }

        // Content: one auto-sized text block.
        RectTransform content = scrollRect.content;
        for (int i = content.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(content.GetChild(i).gameObject);

        foreach (LayoutGroup group in content.GetComponents<LayoutGroup>())
            Object.DestroyImmediate(group);

        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = new Vector2(0f, content.sizeDelta.y);

        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(30, 30, 20, 30);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        var fitter = content.GetComponent<ContentSizeFitter>();
        if (fitter == null) fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var textObject = new GameObject("CreditsText", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.layer = content.gameObject.layer;
        textObject.transform.SetParent(content, false);

        var creditsText = textObject.GetComponent<TextMeshProUGUI>();
        if (title != null)
        {
            creditsText.font = title.font;
        }
        creditsText.fontSize = 30;
        creditsText.color = Color.white;
        creditsText.alignment = TextAlignmentOptions.Top;
        creditsText.richText = true;
        creditsText.raycastTarget = false;

        // Close button -> MainMenu.BackToMainMenu
        Button closeButton = FindComponent<Button>(panel.transform, "Button_Close");
        if (closeButton != null)
        {
            for (int i = closeButton.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                UnityEventTools.RemovePersistentListener(closeButton.onClick, i);
            UnityEventTools.AddPersistentListener(closeButton.onClick, mainMenu.BackToMainMenu);
        }

        // Component that fills the text from the data asset.
        CreditsMenu creditsMenu = creditsRoot.GetComponent<CreditsMenu>();
        if (creditsMenu == null) creditsMenu = Undo.AddComponent<CreditsMenu>(creditsRoot.gameObject);

        var serialized = new SerializedObject(creditsMenu);
        serialized.FindProperty("creditsData").objectReferenceValue = data;
        serialized.FindProperty("creditsText").objectReferenceValue = creditsText;
        serialized.FindProperty("scrollRect").objectReferenceValue = scrollRect;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        creditsMenu.Refresh();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeObject = data;

        EditorUtility.DisplayDialog("Credits",
            "Credits screen built and Menu scene saved.\n\nEdit the entries in " + CreditsDataPath + ".", "OK");
    }

    // The lobby panel carries session-list scripts; keep only UI/TMP components in the copy.
    private static void StripGameplayScripts(GameObject root)
    {
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(child.gameObject);

        var toRemove = new List<MonoBehaviour>();
        foreach (MonoBehaviour behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (behaviour == null) continue;
            string ns = behaviour.GetType().Namespace ?? string.Empty;
            if (ns.StartsWith("UnityEngine.UI") || ns.StartsWith("TMPro") || ns.StartsWith("UnityEngine.EventSystems"))
                continue;
            toRemove.Add(behaviour);
        }

        // Reverse order: components that depend on others ([RequireComponent]) are usually added later.
        for (int i = toRemove.Count - 1; i >= 0; i--)
        {
            if (toRemove[i] != null) Object.DestroyImmediate(toRemove[i]);
        }
    }

    private static T FindComponent<T>(Transform root, string path) where T : Component
    {
        Transform target = root.Find(path);
        return target != null ? target.GetComponent<T>() : null;
    }

    private static Transform FindInScene(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == name) return root.transform;
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == name) return child;
            }
        }
        return null;
    }

    // ---------- Credits data ----------

    private static CreditsDataSO CreateOrLoadCreditsData()
    {
        var data = AssetDatabase.LoadAssetAtPath<CreditsDataSO>(CreditsDataPath);
        if (data != null) return data; // keep the user's edits

        if (!AssetDatabase.IsValidFolder(CreditsDataFolder))
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "UI");

        data = ScriptableObject.CreateInstance<CreditsDataSO>();
        FillDefaults(data);
        AssetDatabase.CreateAsset(data, CreditsDataPath);
        AssetDatabase.SaveAssets();
        return data;
    }

    private static void FillDefaults(CreditsDataSO data)
    {
        data.sections = new List<CreditsDataSO.Section>
        {
            Section("Art, Models & VFX",
                Entry("GUI Pro - Casual Game", "Layer Lab"),
                Entry("Water Guns Pack", "Polygonal Studios"),
                Entry("Fantasy Pack", "ithappy"),
                Entry("Platformer 2 - Obstacles", "ithappy"),
                Entry("Prototype Map", ""),
                Entry("Master Stylized FX", ""),
                Entry("Stylized Shoot & Hit VFX", "VFX Klaus")),

            Section("Fonts",
                Entry("Lilita One", "Juan Montoreano", "SIL Open Font License"),
                Entry("Liberation Sans", "", "SIL Open Font License")),

            Section("Tools",
                Entry("Odin Inspector", "Sirenix"),
                Entry("Text Animator for Unity", "Febucci"),
                Entry("vFolders", "kubacho lab"),
                Entry("Sortify", "")),

            Section("Unity",
                Entry("Starter Assets - Third Person", "Unity Technologies", "Unity Companion License"),
                Entry("Netcode for GameObjects", "Unity Technologies"),
                Entry("Unity Multiplayer Services", "Unity Technologies"),
                Entry("Cinemachine", "Unity Technologies"),
                Entry("Universal Render Pipeline", "Unity Technologies"),
                Entry("TextMesh Pro", "Unity Technologies")),
        };
    }

    private static CreditsDataSO.Section Section(string title, params CreditsDataSO.Entry[] entries)
    {
        return new CreditsDataSO.Section { title = title, entries = new List<CreditsDataSO.Entry>(entries) };
    }

    private static CreditsDataSO.Entry Entry(string name, string author, string note = "")
    {
        return new CreditsDataSO.Entry { name = name, author = author, note = note };
    }
}
