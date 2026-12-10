using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// One-shot tool to stop depending on the "All In 1 3D Shader" asset:
// 1. Generates our own rounded cube mesh (same size/pivot as the old RoundedCube.fbx).
// 2. Swaps every mesh/material from the AllIn13DShader folder used by our prefabs and scenes.
// 3. Deletes the AllIn13DShader folder and the unused materials that depended on it.
// Run it from the menu: Tools > Color Challenge > Remove AllIn1 Shader. Delete this script afterwards.
public static class RemoveAllIn1Tool
{
    private const string AllInFolder = "Assets/ThirdPartyAssets/AllIn13DShader";
    private const string OldCubePath = AllInFolder + "/Demo/Models/RoundedCube.fbx";
    private const string NewMeshFolder = "Assets/Models";
    private const string NewMeshPath = NewMeshFolder + "/RoundedCube.asset";

    private static readonly string[] UnusedMaterialsToDelete =
    {
        "Assets/Materials/M_Player.mat",
        "Assets/Materials/M_Grid.mat",
    };

    // Bevel radius as a fraction of the smallest side, and segments around each rounded edge.
    private const float BevelRatio = 0.15f;
    private const int BevelSegments = 5;

    [MenuItem("Tools/Color Challenge/Remove AllIn1 Shader")]
    public static void Run()
    {
        if (!AssetDatabase.IsValidFolder(AllInFolder))
        {
            EditorUtility.DisplayDialog("Remove AllIn1", "The AllIn13DShader folder is already gone.", "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog("Remove AllIn1",
                "This will create Assets/Models/RoundedCube.asset, replace the AllIn1 cube in all prefabs/scenes " +
                "and then DELETE " + AllInFolder + ".\n\nCommit or back up the project first. Continue?",
                "Continue", "Cancel"))
            return;

        Mesh newMesh = CreateOrUpdateRoundedCube();
        Material fallbackMaterial = GetDefaultMaterial();

        int changedPrefabs = ReplaceInPrefabs(newMesh, fallbackMaterial);
        int changedScenes = ReplaceInScenes(newMesh, fallbackMaterial);

        int remaining = CountRemainingReferences();
        if (remaining > 0)
        {
            EditorUtility.DisplayDialog("Remove AllIn1",
                $"Replaced in {changedPrefabs} prefab(s) and {changedScenes} scene(s), but {remaining} asset(s) " +
                "still reference AllIn1 (see Console). The folder was NOT deleted.", "OK");
            return;
        }

        foreach (string path in UnusedMaterialsToDelete)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        }
        AssetDatabase.DeleteAsset(AllInFolder);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Remove AllIn1",
            $"Done. Replaced in {changedPrefabs} prefab(s) and {changedScenes} scene(s), and deleted the AllIn1 folder.\n\n" +
            "You can now delete Assets/Editor/RemoveAllIn1Tool.cs.", "OK");
    }

    // ---------- Mesh generation ----------

    private static Mesh CreateOrUpdateRoundedCube()
    {
        // Match the old cube's size and pivot so colliders, liquid fill and transforms keep working.
        Bounds bounds = new Bounds(Vector3.zero, Vector3.one);
        Mesh oldMesh = AssetDatabase.LoadAssetAtPath<Mesh>(OldCubePath);
        if (oldMesh != null) bounds = oldMesh.bounds;

        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(NewMeshPath);
        bool isNew = mesh == null;
        if (isNew) mesh = new Mesh();

        BuildRoundedCube(mesh, bounds.center, bounds.size);
        mesh.name = "RoundedCube";

        if (isNew)
        {
            if (!AssetDatabase.IsValidFolder(NewMeshFolder))
                AssetDatabase.CreateFolder("Assets", "Models");
            AssetDatabase.CreateAsset(mesh, NewMeshPath);
        }
        else
        {
            EditorUtility.SetDirty(mesh);
        }

        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<Mesh>(NewMeshPath);
    }

    private static void BuildRoundedCube(Mesh mesh, Vector3 center, Vector3 size)
    {
        Vector3 half = size * 0.5f;
        float radius = Mathf.Min(size.x, Mathf.Min(size.y, size.z)) * BevelRatio;
        Vector3 inner = half - Vector3.one * radius;

        // Each face is a grid; vertices are pushed onto the rounded surface around an inner box.
        (Vector3 normal, Vector3 u, Vector3 v)[] faces =
        {
            (Vector3.right,   Vector3.forward, Vector3.up),
            (Vector3.left,    Vector3.back,    Vector3.up),
            (Vector3.up,      Vector3.right,   Vector3.forward),
            (Vector3.down,    Vector3.right,   Vector3.back),
            (Vector3.forward, Vector3.left,    Vector3.up),
            (Vector3.back,    Vector3.right,   Vector3.up),
        };

        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();

        foreach (var (n, u, v) in faces)
        {
            float halfU = Mathf.Abs(Vector3.Dot(half, u));
            float halfV = Mathf.Abs(Vector3.Dot(half, v));
            float halfN = Mathf.Abs(Vector3.Dot(half, n));
            float[] us = AxisSteps(halfU, radius);
            float[] vs = AxisSteps(halfV, radius);

            int start = vertices.Count;
            for (int j = 0; j < vs.Length; j++)
            {
                for (int i = 0; i < us.Length; i++)
                {
                    Vector3 p = n * halfN + u * us[i] + v * vs[j];
                    Vector3 clamped = new Vector3(
                        Mathf.Clamp(p.x, -inner.x, inner.x),
                        Mathf.Clamp(p.y, -inner.y, inner.y),
                        Mathf.Clamp(p.z, -inner.z, inner.z));
                    Vector3 dir = p - clamped;
                    Vector3 normal = dir.sqrMagnitude > 1e-12f ? dir.normalized : n;

                    vertices.Add(center + clamped + normal * radius);
                    normals.Add(normal);
                    uvs.Add(new Vector2(
                        (us[i] + halfU) / (2f * halfU),
                        (vs[j] + halfV) / (2f * halfV)));
                }
            }

            // Unity front faces are clockwise. When cross(u, v) points into the cube, u/v read as
            // right/up seen from outside, so the clockwise order is a -> d -> c.
            bool flip = Vector3.Dot(Vector3.Cross(u, v), n) < 0f;
            int row = us.Length;
            for (int j = 0; j < vs.Length - 1; j++)
            {
                for (int i = 0; i < us.Length - 1; i++)
                {
                    int a = start + j * row + i;
                    int b = a + 1;
                    int d = a + row;
                    int c = d + 1;

                    if (flip)
                    {
                        triangles.Add(a); triangles.Add(c); triangles.Add(b);
                        triangles.Add(a); triangles.Add(d); triangles.Add(c);
                    }
                    else
                    {
                        triangles.Add(a); triangles.Add(b); triangles.Add(c);
                        triangles.Add(a); triangles.Add(c); triangles.Add(d);
                    }
                }
            }
        }

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
    }

    // Grid coordinates along one face axis: dense inside the bevels, one span across the flat middle.
    private static float[] AxisSteps(float halfExtent, float radius)
    {
        var steps = new List<float>();
        for (int i = 0; i <= BevelSegments; i++)
        {
            float angle = (Mathf.PI * 0.5f) * i / BevelSegments;
            steps.Add(-halfExtent + radius * (1f - Mathf.Cos(angle)));
        }
        for (int i = BevelSegments; i >= 0; i--)
        {
            float angle = (Mathf.PI * 0.5f) * i / BevelSegments;
            steps.Add(halfExtent - radius * (1f - Mathf.Cos(angle)));
        }
        return steps.ToArray();
    }

    // ---------- Reference replacement ----------

    private static bool IsAllInAsset(Object obj)
    {
        if (obj == null) return false;
        string path = AssetDatabase.GetAssetPath(obj);
        return path.StartsWith(AllInFolder + "/");
    }

    private static bool ReplaceOnObject(GameObject root, Mesh newMesh, Material fallbackMaterial)
    {
        bool changed = false;

        foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))
        {
            if (IsAllInAsset(filter.sharedMesh)) { filter.sharedMesh = newMesh; changed = true; }
        }

        foreach (MeshCollider collider in root.GetComponentsInChildren<MeshCollider>(true))
        {
            if (IsAllInAsset(collider.sharedMesh)) { collider.sharedMesh = newMesh; changed = true; }
        }

        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            Material[] materials = renderer.sharedMaterials;
            bool materialChanged = false;
            for (int i = 0; i < materials.Length; i++)
            {
                if (IsAllInAsset(materials[i])) { materials[i] = fallbackMaterial; materialChanged = true; }
            }
            if (materialChanged) { renderer.sharedMaterials = materials; changed = true; }
        }

        return changed;
    }

    private static int ReplaceInPrefabs(Mesh newMesh, Material fallbackMaterial)
    {
        int count = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.StartsWith(AllInFolder + "/")) continue;
            if (!DependsOnAllIn(path)) continue;

            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                if (ReplaceOnObject(root, newMesh, fallbackMaterial))
                {
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                    Debug.Log($"[RemoveAllIn1] Updated prefab {path}");
                    count++;
                }
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
        return count;
    }

    private static int ReplaceInScenes(Mesh newMesh, Material fallbackMaterial)
    {
        int count = 0;
        var setup = UnityEditor.SceneManagement.EditorSceneManager.GetSceneManagerSetup();
        if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return 0;

        foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.StartsWith("Assets/ThirdPartyAssets/")) continue;
            if (!DependsOnAllIn(path)) continue;

            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path,
                UnityEditor.SceneManagement.OpenSceneMode.Single);
            bool changed = false;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                changed |= ReplaceOnObject(root, newMesh, fallbackMaterial);
            }
            if (changed)
            {
                UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
                Debug.Log($"[RemoveAllIn1] Updated scene {path}");
                count++;
            }
        }

        if (setup.Length > 0)
            UnityEditor.SceneManagement.EditorSceneManager.RestoreSceneManagerSetup(setup);
        return count;
    }

    private static bool DependsOnAllIn(string assetPath)
    {
        foreach (string dependency in AssetDatabase.GetDependencies(assetPath, false))
        {
            if (dependency.StartsWith(AllInFolder + "/")) return true;
        }
        return false;
    }

    private static int CountRemainingReferences()
    {
        int remaining = 0;
        var paths = new List<string>();
        foreach (string filter in new[] { "t:Prefab", "t:Scene", "t:Material" })
        {
            foreach (string guid in AssetDatabase.FindAssets(filter, new[] { "Assets" }))
                paths.Add(AssetDatabase.GUIDToAssetPath(guid));
        }

        foreach (string path in paths)
        {
            if (path.StartsWith(AllInFolder + "/")) continue;
            if (System.Array.IndexOf(UnusedMaterialsToDelete, path) >= 0) continue;

            foreach (string dependency in AssetDatabase.GetDependencies(path, true))
            {
                if (!dependency.StartsWith(AllInFolder + "/")) continue;
                Debug.LogWarning($"[RemoveAllIn1] Still references AllIn1: {path} -> {dependency}");
                remaining++;
                break;
            }
        }
        return remaining;
    }

    private static Material GetDefaultMaterial()
    {
        RenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline;
        if (pipeline != null && pipeline.defaultMaterial != null)
            return pipeline.defaultMaterial;
        return AssetDatabase.GetBuiltinExtraResource<Material>("Default-Material.mat");
    }
}
