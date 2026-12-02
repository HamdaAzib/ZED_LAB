# ZED LAB

Jeu de plateforme 2D développé avec **Unity 6**. Dexter doit réparer un laboratoire en pleine catastrophe, niveau après niveau, avant que le temps ne s'écoule. Chaque niveau introduit de nouveaux obstacles, énigmes et pièges, jusqu'à la fusion finale du réacteur.

> Projet pédagogique réalisé dans le cadre d'un cours de multimédia. Ce dépôt contient le projet Unity complet.

## Captures d'écran

<table>
  <tr>
    <td align="center"><img src="ScreenShots/MainMenu.png" alt="Menu principal" width="100%"><br><sub>Menu principal</sub></td>
    <td align="center"><img src="ScreenShots/Options.png" alt="Options" width="100%"><br><sub>Options</sub></td>
    <td align="center"><img src="ScreenShots/PAUSE_PANNEL.png" alt="Menu pause" width="100%"><br><sub>Menu pause</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="ScreenShots/LVL1.png" alt="Niveau 1" width="100%"><br><sub>Niveau 1 : le labo en chaos</sub></td>
    <td align="center"><img src="ScreenShots/LVL2.png" alt="Niveau 2" width="100%"><br><sub>Niveau 2 : fuites et lasers</sub></td>
    <td align="center"><img src="ScreenShots/LVL3.png" alt="Niveau 3" width="100%"><br><sub>Niveau 3 : haute tension</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="ScreenShots/LVL4.png" alt="Niveau 4" width="100%"><br><sub>Niveau 4 : sabotage</sub></td>
    <td align="center"><img src="ScreenShots/LVL5.png" alt="Niveau 5" width="100%"><br><sub>Niveau 5 : fusion</sub></td>
    <td></td>
  </tr>
</table>

## Sommaire

- [Captures d'écran](#captures-décran)
- [Fonctionnalités](#fonctionnalités)
- [Commandes](#commandes)
- [Les 5 niveaux](#les-5-niveaux)
- [Installation](#installation)
- [Structure du projet](#structure-du-projet)
- [Scripts principaux](#scripts-principaux)
- [Outils d'éditeur](#outils-déditeur)
- [Crédits et avertissement](#crédits-et-avertissement)

## Fonctionnalités

- Menu principal (Start Game, Options avec réglage du volume, Quit Game)
- Menu pause complet (touche Échap ou bouton **II**) : Continue, Options, Quit Game
- 5 niveaux de difficulté croissante, chacun avec un fond et une ambiance propres
- Système de missions affiché à l'écran, chronomètre et sac à dos (objets à ramasser)
- Points de vie, dégâts, trousses de soin, réapparition au départ
- Portes de sortie verrouillées jusqu'à la fin de toutes les missions
- Obstacles variés : réparations, énigmes, mini-jeux, pièges, ennemis et zones dangereuses

## Commandes

| Action | Touche |
|---|---|
| Se déplacer | Flèches gauche / droite ou A / D (Q / D en AZERTY) |
| Sauter | Espace |
| Réparer, actionner, interagir | **E** (maintenir pour réparer) |
| Mini-jeu des flèches | Flèches du clavier |
| Pause | Échap ou bouton **II** |

## Les 5 niveaux

| Niveau | Thème | Principales nouveautés |
|---|---|---|
| **1** | Le labo en chaos | Réparation en maintenant E, objets à ramasser (extincteur, échantillons), flaque toxique, incendie, chronomètre, bonus de temps |
| **2** | Fuites et lasers | Nuage de gaz qui grossit, vannes à fermer dans l'ordre, lasers cadencés, masque à gaz |
| **3** | Haute tension | Foudre avec avertissement, réparation interrompue quand on est touché, porte de sécurité verrouillée (fusible), mini-jeu de séquence de flèches |
| **4** | Sabotage | Obscurité avec lampe torche, robots de patrouille, consoles de brouillage, trousses de soin, séquence à mémoriser, pas de régénération |
| **5** | Fusion | Mur de contamination qui avance, leviers synchronisés, tapis roulants qui s'inversent, plaques de pression à mémoriser, fausse sortie piégée, réacteur final sous la foudre |

## Installation

### Prérequis

- **Unity Hub** et **Unity 6** (développé avec la version `6000.6.5f1`)
- Packages utilisés : **Input System** (nouveau système d'entrée), **TextMeshPro**, **2D Sprite**

### Lancer le projet

1. Clone le dépôt :
   ```bash
   git clone https://github.com/TON-PSEUDO/zed-lab.git
   ```
2. Dans **Unity Hub**, clique sur **Add → Add project from disk** et choisis le dossier cloné.
3. Ouvre le projet avec la version d'Unity indiquée (la première ouverture est longue : Unity recrée le dossier `Library`).
4. Si une fenêtre propose d'importer **TMP Essentials**, accepte.
5. Ouvre la scène `Assets/Scenes/MainMenu` et clique sur **Play**.

### Réglages du projet

- **Edit → Project Settings → Player → Other Settings → Active Input Handling** : `Input System Package (New)` ou `Both`
- **Edit → Project Settings → Editor** : Version Control sur `Visible Meta Files`, Asset Serialization sur `Force Text`
- **File → Build Profiles**, ordre des scènes : `MainMenu` (0), `Level1` (1), `Level2` (2), `Level3` (3), `Level4` (4), `Level5` (5)

## Structure du projet

```
Assets/
 ├ Scenes/          MainMenu, Level1 ... Level5
 ├ Scripts/         Code du jeu
 ├ Sprites/         Fonds, personnages, objets, interface
 ├ Editor/          Outils d'éditeur (vérification des niveaux)
 ├ Animations/
 └ TextMesh Pro/
Packages/
ProjectSettings/
ScreenShots/       Captures d'écran du README
```

## Scripts principaux

| Script | Rôle |
|---|---|
| `MenuController` | Menu principal (Start, Options, Quit) |
| `AutoPauseMenu` / `PauseMenu` | Menu pause |
| `PlayerController`, `PlayerHealth`, `CameraFollow` | Déplacement, vie et caméra |
| `ObstacleManager` | Missions, chronomètre, sac à dos, verrouillage de la porte de sortie |
| `Mission` (classe de base) | `Repairable`, `CollectMission`, `ValveSequence`, `SequencePanel`, `LockedGate`, `TimedLevers`, `PlateSequence` |
| `Collectible`, `Inventory` | Objets à ramasser et sac à dos |
| `HazardZone`, `GrowingHazard`, `LaserBeam`, `LightningStrike` | Zones et obstacles dangereux |
| `Patroller`, `StunConsole`, `DarknessEffect` | Robots, brouillage, obscurité |
| `AdvancingHazard`, `ConveyorBelt`, `FakeExit`, `Lever`, `PressurePlate` | Mécaniques du niveau final |
| `LevelExit` | Passage au niveau suivant |

## Outils d'éditeur

Dans le menu **Tools** d'Unity :

- **Vérifier le niveau (scène ouverte)** : analyse la scène et signale les obstacles mal configurés dans la Console
- **Nettoyer les scripts manquants (scène ouverte)** : retire les composants dont le script a disparu

## Crédits et avertissement

- Conception, scènes et intégration : HAMDA AZIB
- Le personnage de Dexter provient de la série *Dexter's Laboratory* et appartient à ses ayants droit. Il est utilisé ici uniquement dans un cadre scolaire et non commercial. **Remplace-le par un personnage original avant toute diffusion publique ou commerciale du jeu.**
- Les fonds et sprites d'objets du jeu ont été créés spécialement pour le projet.

## Licence

Projet pédagogique, aucune licence n'est définie pour le moment. Tous droits réservés, sauf mention contraire.
