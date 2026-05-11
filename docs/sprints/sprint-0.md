# Sprint 0 — Foundation
**Agent** : Product Manager  
**Durée** : 2 semaines (S1–S2)  
**Objectif** : Architecture opérationnelle + validation 1-tap fonctionnelle

---

## Objectif du Sprint

À la fin du Sprint 0, on doit pouvoir :
1. Créer une habitude depuis l'app
2. La valider en 1 tap avec une célébration visible
3. Que ça fonctionne sans connexion internet
4. Que les données soient synchronisées avec Supabase quand la connexion revient

---

## User Stories

### US-001 — Initialisation Unity
**En tant que** développeur,  
**je veux** un projet Unity 2D LTS configuré avec la bonne structure de dossiers et CI/CD,  
**afin de** pouvoir travailler en équipe sans conflits et avec des builds automatisés.

**Critères d'acceptation :**
- [ ] Projet Unity créé, versionné sur GitHub (`main` + `develop`)
- [ ] Structure `Systems/`, `Views/`, `Data/`, `Tests/` en place
- [ ] GitHub Actions : test + build Android + build iOS (< 20 min)
- [ ] `.gitignore` Unity configuré (pas de Library/ versionnée)

**Effort** : 3 points | **RICE** : 15 | **Assigné** : Dev Lead

---

### US-002 — Backend Supabase
**En tant que** joueur,  
**je veux** que mon compte et mes données soient stockés de manière sécurisée,  
**afin de** retrouver ma progression sur n'importe quel appareil.

**Critères d'acceptation :**
- [ ] Supabase projet créé (région EU West pour RGPD)
- [ ] Tables créées : `users`, `habits`, `habit_validations`, `characters`, `quests`, `sessions`
- [ ] RLS activé et testé sur toutes les tables
- [ ] Auth Supabase (email + anonyme) intégrée dans Unity
- [ ] Connexion Unity ↔ Supabase validée (test CRUD)

**Effort** : 5 points | **RICE** : 12 | **Assigné** : Dev Lead

---

### US-003 — HabitEngine (CRUD)
**En tant que** joueur,  
**je veux** créer, modifier et supprimer mes habitudes,  
**afin de** personnaliser mon suivi quotidien.

**Critères d'acceptation :**
- [ ] `HabitEngine.CreateHabit(name, icon, frequency)` fonctionnel
- [ ] `HabitEngine.GetTodayHabits()` retourne les bonnes habitudes selon la fréquence
- [ ] `HabitEngine.DeleteHabit(id)` fonctionnel (soft delete)
- [ ] Limite de 5 habitudes actives respectée (version gratuite)
- [ ] Tests unitaires : 100% des cas nominaux + cas limites couverts

**Effort** : 5 points | **RICE** : 18 | **Assigné** : Dev Lead

---

### US-004 — Stockage local chiffré
**En tant que** joueur,  
**je veux** que mes données d'habitudes soient stockées localement,  
**afin de** pouvoir utiliser l'app sans connexion internet.

**Critères d'acceptation :**
- [ ] SQLite local intégré (SQLite4Unity ou similaire)
- [ ] Chiffrement AES-256 des données habits et validations
- [ ] Lecture/écriture locale fonctionnelle (benchmark < 50ms)
- [ ] Données lisibles après redémarrage de l'app

**Effort** : 3 points | **RICE** : 14 | **Assigné** : Dev Lead

---

### US-005 — Validation 1-tap
**En tant que** joueur,  
**je veux** valider une habitude en appuyant une seule fois sur un bouton,  
**afin de** maintenir la simplicité et la rapidité d'interaction.

**Critères d'acceptation :**
- [ ] Un tap sur l'habitude → état "validée" (visuellement distinct)
- [ ] Impossibilité de re-valider la même habitude le même jour
- [ ] `ValidationService.Validate(habitId)` émet l'événement `OnHabitValidated`
- [ ] Validation enregistrée localement en < 100ms

**Effort** : 3 points | **RICE** : 20 | **Assigné** : Dev Lead

---

### US-006 — Célébration basique
**En tant que** joueur,  
**je veux** voir une célébration immédiate après avoir validé une habitude,  
**afin de** ressentir une satisfaction instantanée qui renforce le comportement.

**Critères d'acceptation :**
- [ ] Animation de célébration visible en < 2 secondes après le tap
- [ ] Particules colorées (palette : #FF6B9D, #FFD166) pendant 1,5 secondes
- [ ] SFX de célébration joué (son placeholder acceptable pour Sprint 0)
- [ ] Animation non bloquante (le joueur peut continuer à naviguer)

**Effort** : 3 points | **RICE** : 16 | **Assigné** : Dev Lead + DA

---

### US-007 — Sync offline → Supabase
**En tant que** joueur,  
**je veux** que mes validations soient synchronisées avec le serveur quand je me reconnecte,  
**afin de** ne jamais perdre ma progression.

**Critères d'acceptation :**
- [ ] Queue locale des validations non synchronisées
- [ ] Sync automatique au démarrage de l'app (si connexion disponible)
- [ ] Sync automatique quand la connexion revient (NetworkReachability)
- [ ] Idempotence : sync d'une validation déjà existante = no-op (pas de doublon)
- [ ] Gestion d'erreur : retry avec backoff exponentiel (max 3 tentatives)

**Effort** : 5 points | **RICE** : 13 | **Assigné** : Dev Lead

---

## Backlog Sprint 0 — Résumé

| ID | User Story | Points | RICE | Assigné |
|---|---|---|---|---|
| US-001 | Init Unity + CI/CD | 3 | 15 | Dev Lead |
| US-002 | Backend Supabase | 5 | 12 | Dev Lead |
| US-003 | HabitEngine CRUD | 5 | 18 | Dev Lead |
| US-004 | Stockage local chiffré | 3 | 14 | Dev Lead |
| US-005 | Validation 1-tap | 3 | 20 | Dev Lead |
| US-006 | Célébration basique | 3 | 16 | Dev Lead + DA |
| US-007 | Sync offline | 5 | 13 | Dev Lead |
| **Total** | | **27 pts** | | |

---

## Risques Sprint 0

| Risque | Probabilité | Impact | Mitigation |
|---|---|---|---|
| Intégration SQLite + chiffrement complexe sur iOS | Moyenne | Haut | POC jour 1, fallback PlayerPrefs si bloquant |
| Build CI/CD Unity > 20 min | Faible | Moyen | Cache Unity Library, split builds |
| RLS Supabase mal configuré | Faible | Critique | Tests de sécurité dédiés (user A ne voit pas user B) |

---

## Définition of Done — Sprint 0

- [ ] Toutes les US passent leurs critères d'acceptation
- [ ] 0 bug P0, 0 bug P1 ouverts
- [ ] Build installable sur TestFlight + Play Console Internal Testing
- [ ] Demo : créer une habitude, valider, célébrer, couper le WiFi, revalider, reconnecter → sync visible
- [ ] README technique à jour dans `docs/tech/`

---

## Sprint Review — Questions clés

1. Est-ce que la validation fonctionne offline sur tous les devices de test ?
2. Est-ce que la célébration apparaît en moins de 2 secondes ?
3. Est-ce que les données sont bien isolées par utilisateur (test RLS) ?
4. Quel est le temps de cold start actuel ? (objectif < 3s)
