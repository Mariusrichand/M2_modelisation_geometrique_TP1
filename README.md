# M2_modelisation_geometrique_TP1


Projet réalisé dans le cadre du cours de Modélisation Géométrique


## Contenu du dépôt
Les scripts C# génèrent procéduralement les maillages sous Unity (`vertices` et `triangles`) sans utiliser de primitives pré-faites :
- `TestTP1.cs` : Exercice 1 — Génération d'un plan paramétrable (`nbLignes`, `nbColonnes`) et export des sommets dans un fichier texte.
- `cylindre.cs` : Exercice 2 — Modélisation d'un cylindre fermé par des disques en éventail (paramètres : rayon, hauteur, méridiens).
- `sphere.cs` : Exercice 3 — Modélisation d'une sphère en coordonnées sphériques avec gestion des pôles Nord et Sud (paramètres : rayon, parallèles, méridiens).
- `cone.cs` : Exercice 4 — Modélisation d'un cône complet ou tronqué (paramètres : rayon, hauteur totale, hauteur de troncature, méridiens).

## Comment tester les scripts
1. Créer un nouveau projet vide sur **Unity**.
2. Importer les fichiers `.cs` dans le dossier `Assets/Scripts/`.
3. Créer un **GameObject vide** dans la scène et lui attacher le script de l'exercice souhaité.
4. Ajuster les paramètres directement dans l'**Inspector** et lancer le mode **Play**.
5. *(Conseil)* Passer la vue Scène en mode **Shaded Wireframe** pour visualiser le maillage triangulaire.
