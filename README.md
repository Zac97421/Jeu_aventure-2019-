# Jeu_Aventure

Petit projet personnel développé en C# WinForms en 2019 à la fin de mon DEP.

## Contexte

Durant mon DEP, j'ai principalement appris à développer des applications sous forme de formulaires avec WinForms dans Visual Studio. À la fin de ma formation, je me suis demandé s'il était possible d'utiliser cette technologie pour créer autre chose que des applications de gestion traditionnelles.

J'ai donc entrepris la création d'un petit jeu d'aventure afin d'explorer les limites de WinForms et d'expérimenter avec le développement de jeux vidéo.

## Pourquoi le projet a été abandonné

Le projet n'a jamais été terminé. En avançant dans le développement, je me suis rendu compte qu'il existait certaines limitations importantes avec WinForms pour ce type d'application.

Le principal obstacle rencontré concernait la gestion de la transparence des PictureBox. Les contrôles ne supportent pas une véritable transparence et affichent uniquement l'arrière-plan de leur conteneur parent, ce qui compliquait considérablement l'affichage des éléments graphiques du jeu.

À ce moment, j'ai décidé d'arrêter le projet et de passer à d'autres apprentissages.

## Objectif du dépôt

Ce dépôt est conservé comme archive d'un ancien projet réalisé pendant ma formation. Il représente l'une de mes premières tentatives de création d'un jeu vidéo et illustre mon désir d'explorer au-delà du contenu enseigné dans le programme.

## Technologies utilisées

- C#
- .NET Framework
- Windows Forms (WinForms)
- Visual Studio

## Exécution

L'exécutable compilé est disponible à l'emplacement suivant :

.\Jeu_Aventure\bin\Debug\Jeu_Aventure.exe

Vous pouvez également ouvrir la solution dans Visual Studio et compiler le projet manuellement.

## Contenu

Le jeu se joue avec ```ASDW```.

```K``` permet d'attaquer. 

Une hitbox a été créée au niveau de l'épée et lorsqu'on touche l'ennemi avec l'épée, le nombre de coups affiché augmente.

Après 5 hit, l'ennemi disparait.
