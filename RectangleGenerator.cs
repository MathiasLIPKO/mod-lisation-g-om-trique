using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Plan : MonoBehaviour
{
    // Nombre de lignes et de colonnes de cases du plan
    public int Nb_Lignes = 1;
    public int Nb_Colonnes = 1;

    // Taille d'une case
    public float tailleCase = 1f;

    void Start()
    {
        CreerPlan();
    }

    void CreerPlan()
    {
        // 1) Création des sommets
        Vector3[] sommets = new Vector3[(Nb_Colonnes + 1) * (Nb_Lignes + 1)];

        int index = 0;
        for (int ligne = 0; ligne <= Nb_Lignes; ligne++)
        {
            for (int col = 0; col <= Nb_Colonnes; col++)
            {
                sommets[index] = new Vector3(col * tailleCase, 0, ligne * tailleCase);
                index++;
            }
        }

        // 2) Création des triangles (2 par case)
        int[] triangles = new int[Nb_Lignes * Nb_Colonnes * 6];

        int t = 0;
        for (int ligne = 0; ligne < Nb_Lignes; ligne++)
        {
            for (int col = 0; col < Nb_Colonnes; col++)
            {
                // Indices des 4 coins de la case
                int basGauche  = ligne * (Nb_Colonnes + 1) + col;
                int basDroite  = basGauche + 1;
                int hautGauche = basGauche + (Nb_Colonnes + 1);
                int hautDroite = hautGauche + 1;

                // Premier triangle
                triangles[t++] = basGauche;
                triangles[t++] = hautGauche;
                triangles[t++] = basDroite;

                // Deuxième triangle
                triangles[t++] = basDroite;
                triangles[t++] = hautGauche;
                triangles[t++] = hautDroite;
            }
        }

        // 3) Création du Mesh et affectation
        Mesh mesh = new Mesh();
        mesh.vertices = sommets;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;

        // 4) Matériau simple pour que le plan soit visible
        GetComponent<MeshRenderer>().material = new Material(Shader.Find("Standard"));
    }
}
