[English](../en/DAILY-USE.md) · [Dansk](../da/DAILY-USE.md) · [Deutsch](../de/DAILY-USE.md) · [Atoutes les langues du guide](USER-GUIDES.md)

# Utilisation quotidienne

[Présentation du produit](https://camera-control-studio.briankristensen.dk/?lang=fr)

**[Voir la caméra sans lancer de réunion](#aper%C3%A7u-de-la-cam%C3%A9ra)**

![Guide rapide pour déplacer la caméra, régler le zoom, activer un préréglage, faire glisser le bouton central et ouvrir le guide complet. Un encadré jaune désigne l’œil en bas de la fenêtre, qui ouvre l’aperçu de la caméra.](../images/quick-guide/fr.png)

*Rédigé pour Camera Control Studio 1.1.5.*

![Camera Control Studio montre le bouton central utilisé comme joystick et le changement de cadrage avec les positions enregistrées pendant une visioconférence](../images/app-zoom-banner.png)

[Dépannage](TROUBLESHOOTING.md)

Camera Control Studio sert à orienter la caméra et à régler le zoom. Votre application vidéo affiche ou enregistre l’image. Un **préréglage** garde un cadrage en mémoire. Un **profil** regroupe votre caméra et ses réglages pour une configuration.

**Préréglages pour la diffusion en direct**

Enregistrez les cadrages dont vous aurez besoin avant le direct. Commencez par un plan d’ensemble de la scène, un gros plan de l’orateur et un plan de la table de café. Donnez aux préréglages des noms faciles à repérer.

Quand la conversation se déplace, cliquez sur **▶** à côté du cadrage suivant. La caméra revient à la position enregistrée. Surveillez l’image dans votre application de diffusion pendant le mouvement.

![Des flèches relient six préréglages à leurs cadrages, dont la scène entière, l’orateur et la table de café.](../images/preset-app-example-4k/preset-app-example-fr.png)

Ouvrez votre application vidéo et choisissez la caméra. Ouvrez Camera Control Studio et choisissez un profil en bas de la fenêtre. Double-cliquez sur le bouton de la caméra dans la roue et sélectionnez la même caméra. Vérifiez l’image dans votre application vidéo pendant le mouvement.

![Molette de direction et curseur de zoom à côté de la liste des préréglages · Aperçu de la caméra](../images/screenshots/1.1.5/fr/main.png)

## Sommaire

- [Général](#général)
- [Aperçu de la caméra](#aper%C3%A7u-de-la-cam%C3%A9ra)
- [1. Activez un préréglage](#1-activez-un-préréglage)
- [2. Affiner le cadrage](#2-affiner-le-cadrage)
- [3. Enregistrez un préréglage temporaire](#3-enregistrez-un-préréglage-temporaire)
- [4. Quitter](#4-quitter)
- [5. Signaler les problèmes](#5-signaler-les-problèmes)
- [Boîte de dialogue d’erreur](#boîte-de-dialogue-derreur)

## Général

Cliquez sur **?** pour obtenir de l'aide. Passez la souris sur un bouton pour voir son nom et son action. Une direction se verrouille à la dernière limite que la caméra peut atteindre. [Comment fonctionne le FOV automatique](SETUP.md#d%C3%A9finir-le-champ-de-vision)

## Aperçu de la caméra

Cliquez sur l’œil en bas de la fenêtre principale et choisissez **Oui**. L’image en direct s’ouvre dans une fenêtre séparée. Fermez-la avant d’utiliser la caméra en réunion ou en diffusion. L’aperçu peut perturber les applications de réunion ou de diffusion qui utilisent cette caméra.

[Connexion et compatibilité](TROUBLESHOOTING.md#aper%C3%A7u-de-la-cam%C3%A9ra) · [Tester votre caméra](HARDWARE-TEST.md)

## 1. Activez un préréglage

Cliquez ▶ sur une ligne de la liste des préréglages ou double-cliquez sur le nom.
Vous pouvez également sélectionner la ligne et appuyer sur Entrée.

| Couleur | Signification |
| --- | --- |
| Jaune | L'application déplace la caméra vers le préréglage. |
| Vert | Le pilote de la caméra signale que les coordonnées enregistrées ont été atteintes. |
| Bleu | Le préréglage n'est pas marqué comme actif. |

Vert signifie que le conducteur signale la position enregistrée et FOV, si elle est enregistrée. Vérifiez l'image dans votre flux. Si le conducteur ne peut pas confirmer le tir à temps, la ligne devient bleue. Lisez le message d'état pour voir ce qui s'est passé.

### Raccourcis des positions

Dans **Paramètres → Préréglages**, choisissez **Ajouter un préréglage permanent** ou **Modifier le préréglage**. Définissez un **Raccourci clavier**, par exemple Ctrl+Maj+1, puis enregistrez. Le raccourci rappelle la position tant que Camera Control Studio est ouvert, même si une autre application est active. Il s’applique à la caméra et au profil actifs.

L’éditeur vous avertit si le raccourci est déjà attribué ou si Windows ne peut pas l’enregistrer. Choisissez une autre combinaison. Pour le retirer, sélectionnez **Aucun raccourci**, puis enregistrez.

![Éditeur de position avec Ctrl, Maj et la touche 1 sélectionnés](../images/screenshots/1.1.5/fr/preset-editor.png)

## 2. Affiner le cadrage

### Panoramique

Utilisez les flèches intérieures pour les déplacements normaux et les flèches extérieures pour les mouvements plus amples. Les flèches diagonales déplacent la caméra sur le côté et vers le haut ou le bas en même temps. Maintenez la flèche pour continuer. Relâchez-la pour arrêter.

![Roue de direction avec deux anneaux de flèches et le bouton de l'appareil photo au centre](../images/screenshots/1.1.5/fr/main.png)

### Bouton caméra au centre de la roue

- **Double-cliquez pour choisir une caméra.** La liste des caméras s'ouvre.
- **HMaintenez et faites glisser.** Démarrez sur l'icône de l'appareil photo. Faites glisser latéralement pour effectuer un panoramique ou de haut en bas pour incliner. Faites glisser un peu pour un mouvement lent ou plus loin pour un mouvement plus rapide, jusqu'à deux fois la vitesse rapide. Relâchez le bouton ou ramenez le pointeur là où vous avez commencé à vous arrêter.

Sous **Paramètres → Panoramique**, vous pouvez désactiver le glisser-déposer ou passer à un simple clic pour la sélection de la caméra. Les deux options sont enregistrées dans le profil actif.

### Zoomer

Utilisez les boutons de la loupe pour zoomer. Maintenez un bouton enfoncé pour répéter l'action.
Faites glisser le curseur pour ajuster le zoom à mesure que vous le déplacez.

### Restaurer le plein cadre

Cliquez sur le bouton carré avec l'icône en forme de cadre sous le bouton de zoom arrière. La caméra effectue un zoom arrière aussi loin que possible et sélectionne son champ de vision le plus large si elle prend en charge ce paramètre. Cela modifie l'image de la caméra. La fenêtre de l'application conserve sa taille.

### Arrêter le panoramique

Appuyez sur Esc pour arrêter un panoramique en cours.

> Le panoramique, l'inclinaison ou le zoom manuel annulent le passage au préréglage et effacent la couleur active.

### Touches fléchées et molette

Activez **Piloter la caméra avec les flèches et la molette** dans **Paramètres → Panoramique**. Cette option est désactivée par défaut. Les commandes fonctionnent uniquement quand la fenêtre principale est active.

Utilisez les flèches pour orienter ou incliner la caméra par pas normaux. Maintenez Maj pour les pas rapides ou Ctrl pour les petits pas. Faites défiler sur les commandes de la caméra pour zoomer. Relâchez la touche ou appuyez sur Échap pour arrêter.

![Option de contrôle avec les flèches et la molette désactivée](../images/screenshots/1.1.5/fr/settings.png)

## 3. Enregistrez un préréglage temporaire

Cliquez sur **+** au-dessus de la liste des préréglages, entrez un nom et enregistrez. La position actuelle apparaît sous les préréglages permanents.
Les préréglages temporaires n'ont pas d'icône. Ils durent jusqu'à la fermeture de l'application et sont conservés séparément pour chaque profil et caméra.

Sélectionnez une ligne temporaire et cliquez sur **×** au-dessus de la liste prédéfinie pour la supprimer. Tous les préréglages temporaires sont supprimés à la fermeture de l'application.
Pour utiliser une position ultérieurement, créez-la sous **Paramètres → Préréglages**. Vous ne pouvez pas modifier ou supprimer les préréglages permanents dans la liste principale.

## 4. Quitter

Si un contrôle échoue, lisez le message dans la zone d'état en bas. La caméra peut ne pas prendre en charge cette fonctionnalité ou être indisponible.

Fermez l'application normalement. L'application mémorise le profil actif et la disposition des fenêtres.

## 5. Signaler les problèmes

Signalez les problèmes ou proposez des fonctionnalités dans **Contact et à propos → Contact**.

Voir [Setup](SETUP.md) pour la direction de la caméra, les préréglages permanents, les paramètres d'image, les profils et les étapes de mouvement.

## Boîte de dialogue d’erreur

Si une erreur inattendue bloque une action, fermez la boîte de dialogue et réessayez. Si elle annonce la fermeture de l’application, relancez-la.

![Boîte de dialogue d’erreur avec boutons de signalement, d’accès au journal et de fermeture](../images/screenshots/1.1.5/fr/error-dialog.png)

**Afficher le journal** sélectionne le journal de diagnostic dans l’Explorateur de fichiers s’il est disponible. **Signaler sur GitHub** propose d’enregistrer un ZIP de support, puis ouvre le modèle de rapport de bogue sur GitHub. Le ZIP peut contenir une capture de la boîte de dialogue, les journaux, les réglages du profil et de la fenêtre et un rapport système. Vérifiez le ZIP, puis joignez-le au brouillon.
