# MOMENTUM — Le RPG où ta vraie vie est le jeu

## Vision
Momentum est un RPG narratif mobile où ton personnage évolue uniquement grâce à tes vraies habitudes quotidiennes.
Basé sur la science comportementale de BJ Fogg (Behavior Model + Tiny Habits).

## Principe
- Chaque habitude réelle → énergie dans le jeu
- Le monde se dégrade si tu négliges une habitude
- Célébration immédiate après chaque action validée
- Aucune punition, 100% renforcement positif

## Structure du projet
```
momentum/
├── .cursor/rules/      → Agents IA spécialisés (CEO, Dev, Marketing, etc.)
├── docs/
│   ├── GDD/            → Game Design Document
│   ├── marketing/      → Stratégie, campagnes, analytics
│   ├── finance/        → Budget, burn rate, projections
│   ├── tech/           → Architecture, ADR, spécifications
│   ├── art/            → Direction artistique, chartes, moodboards
│   └── hr/             → Recrutement, organisation, culture
├── game/               → Projet Unity (à initialiser)
└── assets/             → Art, audio, UI
```

## Équipe IA disponible (agents Cursor)
| Agent | Fichier | Rôle |
|---|---|---|
| CEO | `agent-ceo.mdc` | Vision, stratégie, décisions |
| Game Designer | `agent-game-designer.mdc` | Mécanique, narration, level design |
| Développeur | `agent-developer.mdc` | Unity, backend, technique |
| Directeur Artistique | `agent-artist.mdc` | Pixel art, UI, animation |
| Marketing | `agent-marketing.mdc` | Growth, ASO, social media |
| Commercial | `agent-commercial.mdc` | Publishers, investisseurs, partenariats |
| Product Manager | `agent-pm.mdc` | Roadmap, backlog, sprints |
| Community Manager | `agent-community.mdc` | Discord, joueurs, feedback |
| Sound Designer | `agent-sound.mdc` | Musique, SFX, ambiance |
| QA | `agent-qa.mdc` | Tests, bugs, qualité |
| CFO | `agent-finance.mdc` | Budget, trésorerie, levée de fonds |
| RH | `agent-hr.mdc` | Recrutement, culture, onboarding |

## Comment utiliser les agents
Dans Cursor, mentionnez le rôle souhaité dans votre prompt :
> "En tant que Game Designer, comment structurer le système de sources d'énergie ?"
> "Depuis le point de vue Marketing, quel canal prioriser au lancement ?"

## Stack technique cible
- **Moteur** : Unity 2D (LTS)
- **Backend** : Supabase
- **Notifications** : Firebase Cloud Messaging
- **Art** : Aseprite (pixel art)
- **CI/CD** : GitHub Actions + Unity Cloud Build

## Roadmap MVP (3 mois)
- **M1** : Prototype habits + validation + célébration
- **M2** : Narration + dégradation visuelle du monde
- **M3** : Onboarding + partage social + bêta
