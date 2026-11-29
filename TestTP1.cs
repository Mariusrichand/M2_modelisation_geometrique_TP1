using System.IO;
using UnityEngine;

public class TestTP1 : MonoBehaviour
{
    public int nbLignes = 5;
    public int nbColonnes = 5;
    public float largeur = 5.0f;
    public float hauteur = 5.0f;

    public string exportFileName = "Assets/Data/mesh_export.txt";

    void Start()
    {
        Mesh mesh = GenerateGridPlane(nbLignes, nbColonnes, largeur, hauteur);
        GetComponent<MeshFilter>().mesh = mesh;

        // Matériau simple
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        renderer.material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        renderer.material.color = Color.yellow;

        // écriture de fichier
        ExportMeshToFile(mesh, exportFileName);
    }

    Mesh GenerateGridPlane(int rows, int cols, float width, float height)
    {
        Mesh mesh = new Mesh();

        int numVertices = (rows + 1) * (cols + 1);
        Vector3[] vertices = new Vector3[numVertices];
        Vector2[] uv = new Vector2[numVertices];

        float colStep = width / (float)cols;
        float rowStep = height / (float)rows;

        // Génération des sommets
        for (int i = 0; i <= rows; i++)
        {
            for (int j = 0; j <= cols; j++)
            {
                int index = i * (cols + 1) + j;
                vertices[index] = new Vector3(j * colStep, i * rowStep, 0);
                uv[index] = new Vector2((float)j / cols, (float)i / rows);
            }
        }

        // Génération des triangles
        int numTriangles = rows * cols * 2;
        int[] triangles = new int[numTriangles * 3];
        int tIndex = 0;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int bottomLeft = i * (cols + 1) + j;
                int bottomRight = bottomLeft + 1;
                int topLeft = (i + 1) * (cols + 1) + j;
                int topRight = topLeft + 1;

                // Triangle 1
                triangles[tIndex++] = bottomLeft;
                triangles[tIndex++] = topLeft;
                triangles[tIndex++] = bottomRight;

                // Triangle 2
                triangles[tIndex++] = bottomRight;
                triangles[tIndex++] = topLeft;
                triangles[tIndex++] = topRight;
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        return mesh;
    }

    void ExportMeshToFile(Mesh mesh, string path)
    {
        // S'assurer que le dossier existe
        string directory = Path.GetDirectoryName(path);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using (StreamWriter writer = new StreamWriter(path))
        {
            writer.WriteLine("# Export des sommets du plan procédural");
            writer.WriteLine(mesh.vertexCount);
            foreach (Vector3 v in mesh.vertices)
            {
                writer.WriteLine($"{v.x} {v.y} {v.z}");
            }
        }
        Debug.Log("Fichier exporté avec succès à : " + path);
    }
}
