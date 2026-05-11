# Game Design Document — MOMENTUM v0.1

**Statut** : Brouillon initial
**Auteur** : Game Designer
**Dernière mise à jour** : Mai 2026

---

## 1. Concept en une phrase
Un RPG narratif mobile où ton personnage évolue uniquement grâce à tes vraies habitudes quotidiennes.

## 2. Piliers de design
1. **Validation immédiate** : Chaque habitude validée = récompense visible en < 2 secondes
2. **Monde vivant** : Le monde évolue visuellement selon l'énergie accumulée
3. **Narration réactive** : L'histoire avance quand le joueur progresse
4. **Zéro punition** : Jamais de perte de progression, seulement des opportunités manquées

## 3. Core Loop
```
[Joueur ouvre l'app]
       ↓
[Voir les habitudes du jour]
       ↓
[Valider en 1 tap]
       ↓
[Célébration (SFX + animation)]
       ↓
[Personnage gagne de l'énergie]
       ↓
[Quête ou dialogue débloqué]
       ↓
[Monde évolue visuellement]
       ↓
[Joueur ferme → notification demain]
```

## 4. Système d'habitudes
- Le joueur définit 1 à 5 habitudes au démarrage (onboarding guidé)
- Chaque habitude a : nom, icône, fréquence (quotidien / hebdo), moment suggéré
- Validation = 1 tap sur l'habitude + confirmation visuelle
- Aucune validation forcée : si le joueur ne valide pas, le monde se teinte légèrement mais rien n'est perdu

## 5. Système d'énergie
| Énergie | Apparence personnage | Monde |
|---|---|---|
| 100% | Brillant, couleurs vives | Fleurs, lumière dorée |
| 60-99% | Normal, couleurs standard | Légère brume |
| 30-59% | Fatigué, couleurs ternes | Brume épaisse, couleurs froides |
| < 30% | Épuisé, noir et blanc partiel | Obscurité progressive |

## 6. Narration
- Univers : monde fantastique nommé "Kairos" (du grec : le bon moment)
- Personnage principal : "L'Habitant" (customisable)
- Antagoniste : Le Vide (représente l'inertie et l'abandon des habitudes)
- Structure narrative : 3 actes, débloqués progressivement selon l'énergie

### Arc narratif MVP
1. **Prologue** : L'Habitant se réveille dans un monde à moitié endormi
2. **Acte 1** : Redécouvrir les habitudes perdues (3 quêtes × 1 habitude)
3. **Acte 2** : *(Post-MVP)* Affronter Le Vide

## 7. Monétisation
- **Gratuit** : Core game complet, 3 habitudes max, 1 acte narratif
- **Premium (2,99€)** : Habitudes illimitées, 3 actes, thèmes visuels
- **Abonnement Coach Mode (1,99€/mois)** : Analytics habits, coaching IA, partage coach

## 8. À définir
- [ ] Système de personalisation du personnage
- [ ] Partage social (screenshot auto)
- [ ] Multijoueur asynchrone (voir les habitudes d'un ami)
- [ ] Intégration HealthKit / Google Fit
