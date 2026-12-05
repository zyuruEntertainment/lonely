using UnityEngine;
using UnityEditor;
using System.IO;

public class TerrainTreeRotationBaker : EditorWindow
{
    private GameObject sourcePrefab;
    private string outputFolder = "Assets";

    [MenuItem("Tools/Terrain Tree/Rotation Baker")]
    static void Open()
    {
        GetWindow<TerrainTreeRotationBaker>(
            "Terrain Tree Baker"
        );
    }

    void OnGUI()
    {
        GUILayout.Label(
            "Terrain Tree Rotation Baker",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space();

        sourcePrefab = (GameObject)EditorGUILayout.ObjectField(
            "Source Prefab",
            sourcePrefab,
            typeof(GameObject),
            false
        );

        outputFolder = EditorGUILayout.TextField(
            "Output Folder",
            outputFolder
        );

        EditorGUILayout.Space();

        if (GUILayout.Button("Bake Prefab Rotation"))
        {
            Bake();
        }
    }

    void Bake()
    {
        if (sourcePrefab == null)
        {
            Debug.LogError("Prefab belum dipilih!");
            return;
        }

        if (!AssetDatabase.IsValidFolder(outputFolder))
        {
            Debug.LogError("Output folder tidak ditemukan!");
            return;
        }

        string sourcePath =
            AssetDatabase.GetAssetPath(sourcePrefab);

        GameObject root =
            PrefabUtility.LoadPrefabContents(sourcePath);

        try
        {
            MeshFilter filter =
                root.GetComponent<MeshFilter>();

            MeshRenderer renderer =
                root.GetComponent<MeshRenderer>();

            if (filter == null || renderer == null)
            {
                Debug.LogError(
                    "Root harus memiliki MeshFilter dan MeshRenderer!"
                );
                return;
            }

            Mesh original = filter.sharedMesh;

            if (original == null || !original.isReadable)
            {
                Debug.LogError(
                    "Mesh kosong atau Read/Write belum aktif!"
                );
                return;
            }

            Quaternion rotation =
                root.transform.localRotation;

            Vector3 originalEuler =
                rotation.eulerAngles;

            Mesh bakedMesh = Instantiate(original);

            bakedMesh.name =
                original.name + "_TerrainBaked";

            // Bake rotation into vertices
            Vector3[] vertices = bakedMesh.vertices;

            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = rotation * vertices[i];
            }

            bakedMesh.vertices = vertices;

            // Rotate normals
            Vector3[] normals = bakedMesh.normals;

            if (normals.Length == vertices.Length)
            {
                for (int i = 0; i < normals.Length; i++)
                {
                    normals[i] =
                        rotation * normals[i];
                }

                bakedMesh.normals = normals;
            }
            else
            {
                bakedMesh.RecalculateNormals();
            }

            // Rotate tangents
            Vector4[] tangents = bakedMesh.tangents;

            if (tangents.Length == vertices.Length)
            {
                for (int i = 0; i < tangents.Length; i++)
                {
                    Vector3 direction = rotation *
                        new Vector3(
                        tangents[i].x,
                        tangents[i].y,
                        tangents[i].z
                    );

                    tangents[i] = new Vector4(
                        direction.x,
                        direction.y,
                        direction.z,
                        tangents[i].w
                    );
                }

                bakedMesh.tangents = tangents;
            }

            bakedMesh.RecalculateBounds();

            string baseName =
                Path.GetFileNameWithoutExtension(sourcePath);

            string meshPath =
                AssetDatabase.GenerateUniqueAssetPath(
                outputFolder + "/" +
                baseName + "_TerrainMesh.asset"
            );

            AssetDatabase.CreateAsset(
                bakedMesh,
                meshPath
            );

            // Assign new mesh
            filter.sharedMesh = bakedMesh;

            // Reset root rotation after baking
            root.transform.localRotation =
                Quaternion.identity;

            string prefabPath =
                AssetDatabase.GenerateUniqueAssetPath(
                outputFolder + "/" +
                baseName + "_TerrainReady.prefab"
            );

            PrefabUtility.SaveAsPrefabAsset(
                root,
                prefabPath
            );

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                "Terrain prefab created!\n" +
                "Original rotation: " + originalEuler +
                "\nMesh: " + meshPath +
                "\nPrefab: " + prefabPath
            );
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
