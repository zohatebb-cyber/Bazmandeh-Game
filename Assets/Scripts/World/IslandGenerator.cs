
using UnityEngine;

public class IslandGenerator : MonoBehaviour
{
    [Header("Island Settings")]
    public int resolution = 100;
    public float islandSize = 250f;
    public float heightScale = 18f;
    public float noiseScale = 0.035f;

    [Header("Materials")]
    public Material landMaterial;
    public Material waterMaterial;

    void Start()
    {
        GenerateIsland();
        CreateOcean();
    }

    void GenerateIsland()
    {
        int size = resolution + 1;
        Vector3[] vertices = new Vector3[size * size];
        int[] triangles = new int[resolution * resolution * 6];

        for (int z = 0; z < size; z++)
        {
            for (int x = 0; x < size; x++)
            {
                float px = (float)x / resolution * 2 - 1;
                float pz = (float)z / resolution * 2 - 1;

                float distance = Mathf.Sqrt(px * px + pz * pz);
                float edge = Mathf.Clamp01(1f - distance);

                float noise = Mathf.PerlinNoise(
                    x * noiseScale, z * noiseScale);

                float height = Mathf.Pow(edge, 1.5f)
                    * noise * heightScale;

                vertices[z * size + x] =
                    new Vector3(px * islandSize,
                    height, pz * islandSize);
            }
        }

        int index = 0;

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                int a = z * size + x;
                int b = a + size;

                triangles[index++] = a;
                triangles[index++] = b;
                triangles[index++] = a + 1;

                triangles[index++] = a + 1;
                triangles[index++] = b;
                triangles[index++] = b + 1;
            }
        }

        Mesh mesh = new Mesh();
        mesh.indexFormat =
            UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GameObject island = new GameObject("Main Island");
        island.transform.parent = transform;

        MeshFilter filter = island.AddComponent<MeshFilter>();
        MeshRenderer renderer = island.AddComponent<MeshRenderer>();
        MeshCollider collider = island.AddComponent<MeshCollider>();

        filter.sharedMesh = mesh;
        collider.sharedMesh = mesh;

        if (landMaterial != null)
            renderer.sharedMaterial = landMaterial;
    }

    void CreateOcean()
    {
        GameObject ocean = GameObject.CreatePrimitive(
            PrimitiveType.Plane);

        ocean.name = "Surrounding Ocean";
        ocean.transform.position = new Vector3(0, -1, 0);
        ocean.transform.localScale = Vector3.one * 100f;

        if (waterMaterial != null)
            ocean.GetComponent<Renderer>().sharedMaterial =
                waterMaterial;
    }
}
