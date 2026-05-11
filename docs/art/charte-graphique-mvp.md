# Charte Graphique — MOMENTUM MVP
**Agent** : Directeur Artistique  
**Version** : 0.1  
**Date** : Mai 2026

---

## 1. Direction Artistique

### Style
**Pixel art expressif** — sprites 32×32, fond de scène en tilesets 16×16.  
L'esthétique évoque les RPG SNES/GBA reinterpretés avec une sensibilité moderne et chaleureuse.

**Mots clés** : organique, chaleureux, vivant, lisible, émotionnel

### Résolution de base
- Canvas : **320×568** (ratio ~9:16 portrait)
- Scale : ×2 sur 640×1136 (iPhone SE), ×3 sur 960×1702 (mid-range)
- Sprites personnage : 32×32 px (affiché à 64×64 ou 96×96 selon écran)

---

## 2. Palette Maîtresse

### Énergie Haute (VIBRANT)
| Rôle | Hex | Usage |
|---|---|---|
| Or chaud | `#FFD166` | Énergie, soleil, XP |
| Vert vif | `#06D6A0` | Monde fleuri, validation |
| Bleu ciel | `#118AB2` | Ciel, eau claire |
| Crème | `#FFF3B0` | Fond clair, lumière |

### Énergie Basse (ÉPUISÉ)
| Rôle | Hex | Usage |
|---|---|---|
| Gris moyen | `#6B6B6B` | Corps personnage fatigué |
| Bleu nuit | `#2D3047` | Fond monde sombre |
| Gris bleuté | `#8D99AE` | Brume, obscurité |
| Presque noir | `#1A1A2E` | Ombres profondes |

### Célébration
| Rôle | Hex | Usage |
|---|---|---|
| Rose vif | `#FF6B9D` | Particules de célébration |
| Jaune or | `#FFD166` | Étoiles, confettis |
| Violet doux | `#C77DFF` | Magie, quête débloquée |

### Neutres UI
| Rôle | Hex | Usage |
|---|---|---|
| Fond principal | `#1C1C2E` | Background global |
| Surface cards | `#2A2A3E` | Panneaux, modales |
| Texte principal | `#F0EBD8` | Tous les textes |
| Texte secondaire | `#9A9AB0` | Labels, dates |
| Séparateur | `#3A3A5C` | Dividers, bordures |

---

## 3. Typographie

### Police principale : **Press Start 2P** (Google Fonts)
- Usage : titres, noms de quêtes, énergie, XP
- Taille min : 8px (pixelisée → lisible à toutes tailles)
- Ne jamais utiliser en italic

### Police narrative : **Nunito** (Google Fonts)
- Usage : dialogues, descriptions, onboarding
- Taille min : 14px (contrainte accessibilité)
- Weight : Regular (400) pour le corps, SemiBold (600) pour les accents

### Règle typographique
> Jamais de texte de moins de 14px en production. Accessibilité obligatoire.

---

## 4. Personnage — États d'Énergie

### Spritesheet : 4 états × 4 frames d'animation = 16 sprites
| État | Nom | Couleurs dominantes | Animation |
|---|---|---|---|
| 80–100% | VIBRANT | Or + vert vif, auréole lumineuse | Rebond léger (idle joyeux) |
| 50–79% | NORMAL | Couleurs standards, neutres | Idle standard |
| 20–49% | FATIGUE | Ternes, légère teinte grise | Idle lent, épaules basses |
| 0–19% | EPUISE | Quasi N&B, 2 couleurs max | Tremblement lent |

**Format livrable** : Aseprite `.ase` + export PNG (spritesheet + JSON Aseprite)  
**Chemin** : `assets/art/character/`

---

## 5. Monde de Kairos — États Visuels

### Sprint 2 : 2 états livrés
| État | Énergie | Description visuelle |
|---|---|---|
| FLORISSANT | > 60% | Couleurs vives, fleurs pixel, lumière dorée, oiseaux |
| BRUMEUX | 30–60% | Teintes froides, brume semi-transparente, moins de détails |

### Post-MVP : 4 états complets
| État | Énergie | Description |
|---|---|---|
| RADIEUX | > 80% | Particules lumineuses, animations enrichies |
| FLORISSANT | 60–80% | Standard joyeux |
| BRUMEUX | 30–60% | Dégradé partiel |
| TÉNÉBREUX | < 30% | Désaturation quasi totale, brume dense |

**Tileset** : 16×16 px, max 32 couleurs par scène  
**Chemin** : `assets/art/world/`

---

## 6. Interface Utilisateur (UI Kit)

### Composants MVP à livrer
| Composant | Taille | Description |
|---|---|---|
| Habit Card | 288×64 px | Carte habitude avec icône, nom, bouton validation |
| Validation Button | 48×48 px | Cercle pulsant, 3 états : idle / pressed / done |
| Energy Bar | 240×16 px | Jauge pixel art, 5 segments de couleur |
| Streak Badge | 32×32 px | Flamme pixel + compteur |
| Celebration Overlay | Fullscreen | Particules + texte XP gainé |
| Quest Popup | 288×160 px | Portrait personnage + texte dialogue |
| Notification Toast | 288×48 px | Habit à valider + icône |

**Chemin** : `assets/ui/`

---

## 7. Animations de Célébration

### Animation principale (validation habitude)
1. **Pulse** (0–0,3s) : bouton s'agrandit à 120% puis revient à 100%
2. **Burst** (0,1–0,8s) : 8–12 particules roses/or explosent depuis le centre
3. **Score** (0,3–1,2s) : "+10 ⚡" monte et disparaît (fade out)
4. **Sparkle** (0,5–1,5s) : 3–5 étoiles tournantes se dissipent

**Durée totale** : 1,5 secondes  
**Son associé** : SFX célébration (voir Sound Designer)

---

## 8. Icônes d'Habitudes (MVP)

Ensemble minimal de 12 icônes pixel art 16×16 :
`meditation`, `run`, `water`, `sleep`, `read`, `gym`, `food`, `journal`, `music`, `breathe`, `walk`, `stretch`

**Chemin** : `assets/art/icons/habits/`

---

## 9. Contraintes Techniques

| Contrainte | Valeur |
|---|---|
| Résolution max sprite | 512×512 px |
| Couleurs par scène | Max 32 (palette limitée) |
| Format export | PNG + JSON (Aseprite format) |
| Atlas Unity | 1 atlas par catégorie (character, world, ui, icons) |
| Taille atlas max | 2048×2048 px |

---

## 10. Accessibilité

- [ ] Tester toute la palette avec simulateur daltonisme (Deuteranopia + Protanopia)
- [ ] Jamais distinguer uniquement par la couleur (toujours + icône ou forme)
- [ ] Mode haute lisibilité : fond uni + texte blanc > 14px pour les dialogs
- [ ] Taille de touch target min : 44×44 px (boutons interactifs)

---

## 11. Pipeline Art → Unity

```
Aseprite
  ├── Export PNG + JSON animation (via script Aseprite)
  ↓
assets/art/ (dossier source)
  ↓
Unity Sprite Atlas (auto-build)
  ↓
Addressable Assets (chargement dynamique par état)
```

**Outils requis** : Aseprite 1.3+, Unity 2D LTS avec Addressables package
