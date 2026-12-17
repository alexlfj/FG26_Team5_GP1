using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class MakePlaneBumpy : MonoBehaviour
{
    [Header("Bump Settings")]
    public float bumpHeight = 1.5f;
    public float bumpFrequency = 0.3f;
    [Range(2, 250)]
    public int resolution = 50;
    public Vector2 noiseOffset;

    private bool needsUpdate = false;

    void OnEnable()
    {
        GenerateBumps();
    }

    // Triggers whenever you change any setting in the Inspector
    void OnValidate()
    {
        needsUpdate = true;
    }

    void Update()
    {
        if (needsUpdate)
        {
            needsUpdate = false;
            GenerateBumps();
        }
    }

    [ContextMenu("Generate Bumps Now")]
    public void GenerateBumps()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        MeshCollider meshCollider = GetComponent<MeshCollider>();

        Mesh mesh = new Mesh();
        mesh.name = "BumpyPlaneMesh";

        float planeSize = 10f;
        int vertsPerLine = resolution + 1;
        Vector3[] vertices = new Vector3[vertsPerLine * vertsPerLine];
        Vector2[] uv = new Vector2[vertices.Length];

        for (int i = 0, z = 0; z <= resolution; z++)
        {
            for (int x = 0; x <= resolution; x++, i++)
            {
                float percentX = (float)x / resolution;
                float percentZ = (float)z / resolution;

                float posX = (percentX - 0.5f) * planeSize;
                float posZ = (percentZ - 0.5f) * planeSize;

                float noiseX = (posX * bumpFrequency) + noiseOffset.x;
                float noiseZ = (posZ * bumpFrequency) + noiseOffset.y;
                float posY = Mathf.PerlinNoise(noiseX, noiseZ) * bumpHeight;

                vertices[i] = new Vector3(posX, posY, posZ);
                uv[i] = new Vector2(percentX, percentZ);
            }
        }

        int[] triangles = new int[resolution * resolution * 6];
        for (int ti = 0, vi = 0, z = 0; z < resolution; z++, vi++)
        {
            for (int x = 0; x < resolution; x++, ti += 6, vi++)
            {
                triangles[ti] = vi;
                triangles[ti + 3] = triangles[ti + 2] = vi + 1;
                triangles[ti + 4] = triangles[ti + 1] = vi + vertsPerLine;
                triangles[ti + 5] = vi + vertsPerLine + 1;
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        meshFilter.sharedMesh = mesh;
        meshCollider.sharedMesh = null;
        meshCollider.sharedMesh = mesh;
    }
}