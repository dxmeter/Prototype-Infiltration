Prototype d'infiltration Unity (URP) pour le cours S08 — Game Lifecycle.
Tu t'introduis dans un supermarché la nuit pour récupérer les 5 ingrédients d'un sandwich, sans te faire repérer par les vigiles.

## Jouer

| Action | Touche |
| Se déplacer | ZQSD / WASD ou flèches |
| Interagir (ouvrir une porte avec une clé) | E |
| Interagir (ramasser les ingrédients) | Passer sur les items |
| Rejouer | Bouton Rejouer à l'écran |

But : récupérer les 5 ingrédients (clés pour ouvrir les portes), éviter les vigiles, puis rejoindre la sortie.
Victoire : tous les ingrédients récupérés + entrée dans la sortie.
Défaite : un vigile t'attrape .

## Réalisé

- GameManager avec les états Ready / Playing / Victory / Defeat ; l'issue est verrouillée une fois la partie finie.
- Objectifs idempotents (Objective.Complete()), extraction refusée s'il manque un objectif.
- Défaite déclenchée par le tir du garde.
- Restart (timeScale = 1 puis rechargement de la scène) et UI : texte de départ, objectifs manquants, victoire, défaite.
- Deux interactions : clés puis portes.
- IA du garde (FSM) : Patrouille → Alerte → Tir.

## Événements (UnityEvent dans l'Inspector)

| Émetteur | Récepteur |

| ExtractionZone.onPlayerEntered | GameManager.OnExtractionReached() |
| Garde onShoot | GameManager.OnPlayerDetected() |
| GameManager.onVictory / onDefeat / onObjectivesMissing | GameUI.ShowVictory / ShowDefeat / ShowObjectivesMissing |
| Bouton Rejouer | GameManager.RestartGame() |

## Non réalisé

Powerups (Event Channels, tests automatisés), état Ready avec écran de démarrage, système de vies, animations, son.

## Crédits

Modèles 3D : Kenney, https://kenney.nl/
Adresse mail : chloe.bluker@ensam.eu
Git : https://github.com/dxmeter/Prototype-Infiltration
