using UnityEngine;

public class sphere : MonoBehaviour
{
    
    public float rayon = 1.0f;
    [Range(3, 64)]
    public int nbMeridiens = 16;
    [Range(2, 64)]
    public int nbParalleles = 8;

    void Start()
    {
        Mesh mesh = GenerateSphere(rayon, nbMeridiens, nbParalleles);
        GetComponent<MeshFilter>().mesh = mesh;

        // matériau simple
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        renderer.material = new Material(Shader.Find("Unlit/Color"));
        renderer.material.color = Color.magenta;
    }

    Mesh GenerateSphere(float r, int m, int p)
    {
        Mesh mesh = new Mesh();

        // Nombre total de sommets
        int totalVertices = 2 + (p - 1) * m;
        Vector3[] vertices = new Vector3[totalVertices];

        int northPoleIndex = 0;
        int southPoleIndex = totalVertices - 1;

        // Pôle Nord 
        vertices[northPoleIndex] = new Vector3(0, 0, r);

        // Pôle Sud 
        vertices[southPoleIndex] = new Vector3(0, 0, -r);

        // Génération des sommets des parallèles et méridiens
        for (int j = 1; j < p; j++)
        {
            float phi = Mathf.PI * j / p; // Angle phi entre 0 et pi
            for (int i = 0; i < m; i++)
            {
                float theta = 2.0f * Mathf.PI * i / m; // Angle theta entre 0 et 2pi

                // Application des formules 
                float x = r * Mathf.Sin(phi) * Mathf.Cos(theta);
                float y = r * Mathf.Sin(phi) * Mathf.Sin(theta);
                float z = r * Mathf.Cos(phi);

                int index = 1 + (j - 1) * m + i;
                vertices[index] = new Vector3(x, y, z);
            }
        }

        // Génération des triangles
        int totalTriangles = m + (p - 2) * m * 2 + m;
        int[] triangles = new int[totalTriangles * 3];
        int tIndex = 0;

        //  Capuchon Nord 
        for (int i = 0; i < m; i++)
        {
            int next = (i + 1) % m;
            triangles[tIndex++] = northPoleIndex;
            triangles[tIndex++] = 1 + i;
            triangles[tIndex++] = 1 + next;
        }

        // Anneaux intermédiaires 
        for (int j = 1; j < p - 1; j++)
        {
            int rowCurrent = 1 + (j - 1) * m;
            int rowNext = 1 + j * m;

            for (int i = 0; i < m; i++)
            {
                int next = (i + 1) % m;

                int bottomLeft = rowCurrent + i;
                int bottomRight = rowCurrent + next;
                int topLeft = rowNext + i;
                int topRight = rowNext + next;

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

        // Capuchon Sud 
        int lastRowStart = 1 + (p - 2) * m;
        for (int i = 0; i < m; i++)
        {
            int next = (i + 1) % m;
            triangles[tIndex++] = southPoleIndex;
            triangles[tIndex++] = lastRowStart + next;
            triangles[tIndex++] = lastRowStart + i;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        return mesh;
    }
}
