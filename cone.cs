using System.Collections.Generic;
using UnityEngine;

public class cone : MonoBehaviour
{
    public float rayonBase = 1.0f;
    public float hauteurTotale = 2.0f;

    [Tooltip("Hauteur à laquelle le cône est tronqué. Si égal à la hauteur totale, le cône est pointu.")]
    public float hauteurTroncature = 1.5f;

    [Range(3, 64)]
    public int nbMeridiens = 16;

    void Start()
    {
        // Sécurité pour s'assurer que la troncature ne dépasse pas la hauteur totale
        float hTrunk = Mathf.Clamp(hauteurTroncature, 0.1f, hauteurTotale);

        Mesh mesh = GenerateCone(rayonBase, hauteurTotale, hTrunk, nbMeridiens);
        GetComponent<MeshFilter>().mesh = mesh;

        // matériau simple
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        renderer.material = new Material(Shader.Find("Unlit/Color"));
        renderer.material.color = Color.yellow;
    }

    Mesh GenerateCone(float rBase, float hTotal, float hTrunk, int m)
    {
        Mesh mesh = new Mesh();
        bool isTruncated = hTrunk < hTotal;

        // Calcul du rayon supérieur en cas de troncature
        float rTop = isTruncated ? rBase * (1.0f - (hTrunk / hTotal)) : 0.0f;

        // Nombre de sommets 
        int totalVertices = (m + 1) + (isTruncated ? (m + 1) : 1);
        Vector3[] vertices = new Vector3[totalVertices];

        // Génération des sommets de la base 
        for (int i = 0; i < m; i++)
        {
            float theta = 2.0f * Mathf.PI * i / m;
            float x = rBase * Mathf.Cos(theta);
            float y = rBase * Mathf.Sin(theta);
            vertices[i] = new Vector3(x, y, 0);
        }
        int centerBottomIndex = m;
        vertices[centerBottomIndex] = new Vector3(0, 0, 0);

        List<int> triangles = new List<int>();

        // Fermeture du disque de la base
        for (int i = 0; i < m; i++)
        {
            int next = (i + 1) % m;
            triangles.Add(centerBottomIndex);
            triangles.Add(next);
            triangles.Add(i);
        }

        if (isTruncated)
        {
            // cone tronque
            int topRingStart = m + 1;

            // Sommets du cercle supérieur
            for (int i = 0; i < m; i++)
            {
                float theta = 2.0f * Mathf.PI * i / m;
                float x = rTop * Mathf.Cos(theta);
                float y = rTop * Mathf.Sin(theta);
                vertices[topRingStart + i] = new Vector3(x, y, hTrunk);
            }
            int centerTopIndex = topRingStart + m;
            vertices[centerTopIndex] = new Vector3(0, 0, hTrunk);

            // Corps du tronc de cône
            for (int i = 0; i < m; i++)
            {
                int next = (i + 1) % m;
                int p0 = i;
                int p1 = next;
                int p2_top = topRingStart + i;
                int p3_top = topRingStart + next;

                // Triangle 1
                triangles.Add(p0);
                triangles.Add(p2_top);
                triangles.Add(p1);

                // Triangle 2
                triangles.Add(p1);
                triangles.Add(p2_top);
                triangles.Add(p3_top);
            }

            // Fermeture du disque supérieur de la troncature
            for (int i = 0; i < m; i++)
            {
                int next = (i + 1) % m;
                triangles.Add(centerTopIndex);
                triangles.Add(topRingStart + i);
                triangles.Add(topRingStart + next);
            }
        }
        else
        {
            // cone complet
            int tipIndex = m + 1;
            vertices[tipIndex] = new Vector3(0, 0, hTotal);

            // Corps du cône
            for (int i = 0; i < m; i++)
            {
                int next = (i + 1) % m;
                triangles.Add(i);
                triangles.Add(next);
                triangles.Add(tipIndex);
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();

        return mesh;
    }
}
