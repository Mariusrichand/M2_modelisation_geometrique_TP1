using UnityEngine;

public class cylindre : MonoBehaviour
{
    
    public float rayon = 1.0f;
    public float hauteur = 2.0f;
    [Range(3, 64)]
    public int nbMeridiens = 16;

    void Start()
    {
        Mesh mesh = GenerateCylinder(rayon, hauteur, nbMeridiens);
        GetComponent<MeshFilter>().mesh = mesh;

        // matériau simple
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        renderer.material = new Material(Shader.Find("Unlit/Color"));
        renderer.material.color = Color.cyan;
    }

    Mesh GenerateCylinder(float r, float h, int m)
    {
        Mesh mesh = new Mesh();

        // Calcul du nombre total de sommets 
        int totalVertices = (m * 2) + 2;
        Vector3[] vertices = new Vector3[totalVertices];

        float halfHeight = h / 2.0f;

        // Génération des sommets des méridiens 
        for (int i = 0; i < m; i++)
        {
            float theta = 2.0f * Mathf.PI * i / m;
            float x = r * Mathf.Cos(theta);
            float y = r * Mathf.Sin(theta);

            // Sommet P_i sur le plan du bas
            vertices[i] = new Vector3(x, y, -halfHeight);

            // Sommet P_i' sur le plan du haut
            vertices[i + m] = new Vector3(x, y, halfHeight);
        }

        // Sommets centraux des disques (pour la fermeture en éventail)
        int centerBottomIndex = m * 2;
        int centerTopIndex = m * 2 + 1;
        vertices[centerBottomIndex] = new Vector3(0, 0, -halfHeight);
        vertices[centerTopIndex] = new Vector3(0, 0, halfHeight);

        // Génération des triangles
        int[] triangles = new int[m * 6 + m * 3 + m * 3];
        int tIndex = 0;

        for (int i = 0; i < m; i++)
        {
            int next = (i + 1) % m;

            // Indices pour le corps (quand on va de i à i+1)
            int p0 = i;              // Bas actuel
            int p1 = next;           // Bas suivant
            int p2_top = i + m;      // Haut actuel
            int p3_top = next + m;   // Haut suivant

            // Corps du cylindre 
            triangles[tIndex++] = p0;
            triangles[tIndex++] = p2_top;
            triangles[tIndex++] = p1;

            triangles[tIndex++] = p1;
            triangles[tIndex++] = p2_top;
            triangles[tIndex++] = p3_top;

            // Disque du bas 
            triangles[tIndex++] = centerBottomIndex;
            triangles[tIndex++] = p1;
            triangles[tIndex++] = p0;

            //  Disque du haut 
            triangles[tIndex++] = centerTopIndex;
            triangles[tIndex++] = p2_top;
            triangles[tIndex++] = p3_top;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        return mesh;
    }
}
