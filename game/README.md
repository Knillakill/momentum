# MOMENTUM — Projet Unity

## Prérequis

- Unity **2022.3.x LTS** (télécharger via Unity Hub)
- .NET SDK 7+ (pour les tests)
- [Supabase CLI](https://supabase.com/docs/guides/cli) (pour le backend local)

## Démarrage rapide

### 1. Ouvrir le projet Unity
```
Unity Hub → Open → sélectionner ce dossier (game/)
```

### 2. Configurer les secrets Supabase
Créer `Assets/StreamingAssets/supabase_config.json` **(ne pas committer)** :
```json
{
  "url": "https://YOUR_PROJECT.supabase.co",
  "anon_key": "YOUR_ANON_KEY"
}
```

### 3. Démarrer le backend local (optionnel pour dev)
```bash
cd ../  # racine du projet
supabase start
# URL locale : http://localhost:54321
# Anon key : visible dans le terminal après démarrage
```

### 4. Lancer les migrations
```bash
supabase db push
```

### 5. Lancer les tests Unity
```
Unity Editor → Window → General → Test Runner → Run All (EditMode)
```

---

## Structure des scripts

```
Assets/Scripts/
├── Systems/
│   ├── HabitEngine/        ← CRUD habitudes + validation (US-003, US-005)
│   ├── ProgressionSystem/  ← Énergie, états personnage (Sprint 1)
│   ├── NarrativeEngine/    ← Quêtes + dialogues GPT-4o (Sprint 1)
│   └── Sync/               ← Offline queue → Supabase (US-007)
├── Data/
│   └── LocalStore.cs       ← Persistance locale AES-256 (US-004)
├── Utils/
│   ├── AESEncryption.cs    ← Chiffrement AES-256-CBC
│   └── DeviceInfo.cs       ← ID device stable
└── Views/
    ├── MainScreenController.cs  ← Orchestrateur principal
    ├── HabitCardView.cs         ← Carte habitude UI
    └── CelebrationView.cs       ← Animation célébration (US-006)

Assets/Tests/
└── EditMode/
    ├── HabitEngineTests.cs      ← 8 tests unitaires
    └── ProgressionSystemTests.cs ← 9 tests unitaires
```

## Architecture Offline-First

```
[Tap "Valider"] → LocalStore (AES-256, < 100ms) → Célébration UI
                                                  → SyncQueue (arrière-plan)
                                                      → Si WiFi : Supabase
                                                      → Si offline : retry × 3
```

## GitHub Actions (CI/CD)

| Workflow | Déclencheur | Durée estimée |
|---|---|---|
| `unity-test.yml` | Push sur main/develop | ~10 min |
| `unity-build.yml` | Push sur main | ~45 min (Android + iOS) |

### Secrets GitHub requis
```
UNITY_LICENSE          ← Fichier de licence Unity (base64)
UNITY_EMAIL            ← Email compte Unity
UNITY_PASSWORD         ← Mot de passe Unity
ANDROID_KEYSTORE_BASE64
ANDROID_KEYSTORE_PASS
ANDROID_KEYALIAS_NAME
ANDROID_KEYALIAS_PASS
FIREBASE_APP_ID_ANDROID
FIREBASE_TOKEN
MATCH_PASSWORD         ← iOS signing (Fastlane Match)
APP_SPECIFIC_PASSWORD  ← Apple ID app-specific password
```

## Conventions de code

- `PascalCase` pour classes et méthodes publiques
- `camelCase` pour variables et champs privés (`_prefixe` pour champs privés)
- Pas de logique dans les MonoBehaviours (séparer View / Logic)
- Toute PR nécessite une review avant merge sur `main`

## Branches

```
main        ← production, builds automatiques
develop     ← intégration, tests CI
feature/*   ← nouvelles fonctionnalités
fix/*       ← correctifs
```
