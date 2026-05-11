# Architecture Technique — MOMENTUM MVP
**Agent** : Développeur Lead  
**Version** : 0.1  
**Date** : Mai 2026  
**Sprint cible** : Sprint 0 (S1–S2)

---

## 1. Vue d'ensemble

```
┌─────────────────────────────────────────────────────┐
│                 MOBILE (Unity 2D LTS)                │
│                                                     │
│  ┌─────────────┐  ┌──────────────┐  ┌───────────┐  │
│  │ HabitEngine │  │ Progression  │  │ Narrative │  │
│  │   (CRUD +   │  │   System     │  │  Engine   │  │
│  │  Validation)│  │ (Energy,XP)  │  │ (GPT-4o) │  │
│  └──────┬──────┘  └──────┬───────┘  └─────┬─────┘  │
│         └────────────────┼────────────────┘        │
│                   ┌──────▼──────┐                   │
│                   │  LocalStore │  ← AES-256         │
│                   │  (SQLite)   │                   │
│                   └──────┬──────┘                   │
│                          │ Sync (queue offline)      │
└──────────────────────────┼──────────────────────────┘
                           │
            ┌──────────────▼──────────────┐
            │        SUPABASE              │
            │  ┌──────────┐ ┌──────────┐  │
            │  │PostgreSQL│ │  Auth    │  │
            │  │  + RLS   │ │  (JWT)   │  │
            │  └──────────┘ └──────────┘  │
            │  ┌──────────┐ ┌──────────┐  │
            │  │ Realtime │ │  Edge    │  │
            │  │  (sync)  │ │Functions │  │
            │  └──────────┘ └──────────┘  │
            └─────────────────────────────┘
                           │
            ┌──────────────▼──────────────┐
            │     FIREBASE (FCM)           │
            │  Notifications contextuelles │
            └─────────────────────────────┘
```

---

## 2. Modules Unity (C#)

### 2.1 HabitEngine
```
Systems/HabitEngine/
├── HabitEngine.cs          ← Service principal (singleton)
├── HabitModel.cs           ← Data class (no MonoBehaviour)
├── HabitRepository.cs      ← Abstraction LocalStore / Supabase
├── ValidationService.cs    ← Logique validation + calcul énergie
└── Tests/
    └── HabitEngineTests.cs ← Tests unitaires (Unity Test Runner)
```

**Responsabilités :**
- CRUD habitudes (Create, Read, Update, Delete)
- Validation en 1 tap → émet `OnHabitValidated(HabitModel, float energyEarned)`
- Calcul streak (jours consécutifs)
- Persistence locale SQLite chiffrée (AES-256)
- Queue de synchronisation offline → Supabase

### 2.2 ProgressionSystem
```
Systems/ProgressionSystem/
├── ProgressionSystem.cs    ← Gestion énergie + XP + niveau
├── EnergyModel.cs          ← Valeur 0–100, états visuels
├── CharacterStateMapper.cs ← Énergie → état visuel (4 états)
└── Tests/
    └── ProgressionTests.cs
```

**États d'énergie :**
| Énergie | État | Sprite | Monde |
|---|---|---|---|
| 80–100% | VIBRANT | couleurs vives | fleurs, lumière dorée |
| 50–79% | NORMAL | couleurs standards | légère brume |
| 20–49% | FATIGUE | couleurs ternes | brume épaisse |
| 0–19% | EPUISE | noir/blanc partiel | obscurité |

### 2.3 NarrativeEngine
```
Systems/NarrativeEngine/
├── NarrativeEngine.cs      ← Déclenchement quêtes
├── QuestModel.cs           ← Données quête
├── DialogueService.cs      ← Appel GPT-4o (avec fallback cache)
├── QuestTrigger.cs         ← Conditions de déblocage
└── Dialogue/
    ├── prologue.json        ← Dialogues statiques Prologue
    └── acte1/              ← Dialogues quêtes Acte 1
```

**Principe :** GPT-4o utilisé pour variation, mais chaque quête a un fallback JSON statique pour fonctionner offline.

---

## 3. Architecture Offline-First

### Flux de validation
```
[Joueur tape "Valider"]
        ↓
[ValidationService.Validate(habitId)]
        ↓
[Écriture locale SQLite (AES-256)]  ← immédiat
        ↓
[Célébration UI + SFX]              ← < 2 secondes
        ↓
[SyncQueue.Enqueue(validation)]     ← en arrière-plan
        ↓
[Si connexion : flush vers Supabase]
        ↓
[Si pas connexion : retry au prochain lancement]
```

### Gestion des conflits
- **Last-Write-Wins** sur les validations (timestamp UTC côté device)
- **Merge additif** : jamais de suppression de validation côté serveur
- **Idempotence** : validation identifiée par `(habit_id, date, device_id)`

---

## 4. Sécurité & RGPD

| Donnée | Stockage | Chiffrement |
|---|---|---|
| Habitudes (nom, icône, fréquence) | SQLite local | AES-256 |
| Validations | SQLite local + Supabase | AES-256 local, HTTPS + RLS cloud |
| Profil utilisateur | Supabase | HTTPS + RLS |
| Tokens auth | Keychain (iOS) / Keystore (Android) | Natif OS |

**Row Level Security Supabase** : chaque table a une politique `user_id = auth.uid()`.

---

## 5. Performance cibles

| Métrique | Cible | Méthode de mesure |
|---|---|---|
| Cold start | < 3 secondes | Unity Profiler + Instruments |
| FPS en jeu | 60 FPS stable | Samsung A52, Pixel 7 |
| Consommation RAM | < 200 MB | Android Memory Profiler |
| Taille APK | < 80 MB | Unity Build Report |
| Taille IPA | < 100 MB | Xcode Organizer |
| Consommation batterie | < 5%/h en jeu | Battery Historian |

---

## 6. CI/CD — GitHub Actions

```yaml
# .github/workflows/build.yml (schéma)
on: [push to main, PR to main]
jobs:
  test:        # Unity Test Runner (EditMode + PlayMode)
  build-android: # Unity Cloud Build → APK
  build-ios:     # Unity Cloud Build → IPA
  deploy-beta:   # Firebase App Distribution (bêta-testeurs)
```

---

## 7. ADR (Architecture Decision Records)

| ADR | Décision | Statut |
|---|---|---|
| ADR-001 | SQLite local vs PlayerPrefs → SQLite (volume données) | Accepté |
| ADR-002 | Supabase vs Firebase Firestore → Supabase (SQL + RLS RGPD) | Accepté |
| ADR-003 | GPT-4o avec fallback statique → obligatoire (offline-first) | Accepté |
| ADR-004 | AES-256 local avant tout sync réseau | Accepté |

---

## 8. Checklist Sprint 0

- [ ] Projet Unity 2D LTS créé, structure de dossiers validée
- [ ] GitHub repo + branch strategy (main/develop/feature/*)
- [ ] CI/CD GitHub Actions : test + build Android + build iOS
- [ ] Supabase projet créé : tables users, habits, habit_validations, characters
- [ ] RLS activé sur toutes les tables
- [ ] HabitEngine implémenté + tests unitaires passants
- [ ] LocalStore SQLite + AES-256 fonctionnel
- [ ] SyncQueue offline → Supabase implémenté
- [ ] Validation 1-tap fonctionnelle (sans UI finale)
- [ ] Build installable sur iOS + Android (TestFlight + Play Console Internal)
