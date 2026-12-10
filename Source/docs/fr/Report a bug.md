# Signaler un problème

[Présentation du produit](https://camera-control-studio.briankristensen.dk/?lang=fr)

*Rédigé pour Camera Control Studio 1.1.5.*

1. Cliquez sur la roue dentée en bas pour ouvrir les paramètres. Sélectionnez **Contact et à propos → Contact → Signaler un problème**.
2. Si une version plus récente existe, choisissez **Oui** pour ouvrir sa page de téléchargement. Installez-la et vérifiez si vous pouvez reproduire le problème. Choisissez **Non** pour continuer vers le brouillon GitHub.
3. Si l’application propose d’enregistrer un ZIP de support, choisissez **Oui** et indiquez où l’enregistrer. Choisissez **Non** pour ouvrir le brouillon sans créer d’archive.

Le lecteur de guides propose les mêmes boutons GitHub.

![Onglet de contact avec les boutons GitHub et ZIP de support](../images/screenshots/1.1.5/fr/issues.png)

## Ajouter des détails et joindre le ZIP

Le bouton ouvre le modèle **Bug report** de GitHub. Indiquez le résultat attendu, le résultat obtenu et les étapes pour reproduire le problème. Précisez les versions de l’application et de Windows. Ajoutez la caméra et le logiciel de capture si nécessaire. Remplissez toutes les sections signalées par un astérisque rouge.

Choisissez **Contact et à propos → Contact → Enregistrer le ZIP de support** pour enregistrer l’archive. Sélectionnez le dossier de destination. L’application affiche le chemin du fichier.

Le ZIP contient une capture de l’application, le fichier `profiles.json` enregistré, la disposition de la fenêtre dans `window.json` et les journaux disponibles dans `Logs`.

Vérifiez si le ZIP contient des données privées, comme des noms de profil, des identifiants de caméra ou des chemins. Glissez vous-même le ZIP ou les fichiers utiles dans la description du brouillon.

![Brouillon GitHub avec la description, la zone de pièces jointes et le bouton Create](../images/reporting/github-new-issue.png)

## Vérifier le type et les étiquettes

Le modèle demande **Bug** dans **Type** et `bug` dans **Labels**. Si ces valeurs manquent et que les champs sont modifiables, sélectionnez-les dans la barre latérale de droite. Sinon, envoyez le ticket. Une personne responsable du projet pourra les ajouter.

![Menu Type de GitHub avec Bug, Task et Feature](../images/reporting/github-issue-type.png)

![Menu Labels de GitHub](../images/reporting/github-issue-labels.png)

Vérifiez la description et les pièces jointes dans **Preview**, puis choisissez **Create**.
