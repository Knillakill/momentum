# Schéma Base de Données — Supabase MVP
**Agent** : Développeur Lead  
**Version** : 0.1  
**Date** : Mai 2026

---

## Tables MVP

### `users`
```sql
CREATE TABLE users (
  id            UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  email         TEXT UNIQUE NOT NULL,
  display_name  TEXT NOT NULL DEFAULT 'L''Habitant',
  avatar_index  INTEGER DEFAULT 0,        -- index sprite personnage
  onboarding_completed BOOLEAN DEFAULT FALSE,
  created_at    TIMESTAMPTZ DEFAULT NOW(),
  updated_at    TIMESTAMPTZ DEFAULT NOW()
);

-- RLS
ALTER TABLE users ENABLE ROW LEVEL SECURITY;
CREATE POLICY "users: own row only"
  ON users FOR ALL
  USING (id = auth.uid());
```

### `habits`
```sql
CREATE TABLE habits (
  id            UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id       UUID REFERENCES users(id) ON DELETE CASCADE NOT NULL,
  name          TEXT NOT NULL,            -- ex: "Méditation"
  icon          TEXT NOT NULL,            -- ex: "meditation", "run", "water"
  frequency     TEXT NOT NULL DEFAULT 'daily', -- 'daily' | 'weekly'
  days_of_week  INTEGER[] DEFAULT '{1,2,3,4,5,6,7}', -- 1=lun...7=dim
  time_of_day   TEXT DEFAULT 'morning',  -- 'morning' | 'afternoon' | 'evening'
  energy_value  FLOAT DEFAULT 10.0,      -- énergie gagnée par validation
  is_active     BOOLEAN DEFAULT TRUE,
  sort_order    INTEGER DEFAULT 0,
  created_at    TIMESTAMPTZ DEFAULT NOW(),
  updated_at    TIMESTAMPTZ DEFAULT NOW()
);

-- RLS
ALTER TABLE habits ENABLE ROW LEVEL SECURITY;
CREATE POLICY "habits: owner only"
  ON habits FOR ALL
  USING (user_id = auth.uid());

-- Contrainte : max 5 habitudes actives par user (free tier)
CREATE OR REPLACE FUNCTION check_habit_limit()
RETURNS TRIGGER AS $$
BEGIN
  IF (SELECT COUNT(*) FROM habits WHERE user_id = NEW.user_id AND is_active = TRUE) >= 5 THEN
    RAISE EXCEPTION 'Limite de 5 habitudes atteinte (version gratuite)';
  END IF;
  RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER enforce_habit_limit
  BEFORE INSERT ON habits
  FOR EACH ROW EXECUTE FUNCTION check_habit_limit();
```

### `habit_validations`
```sql
CREATE TABLE habit_validations (
  id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  habit_id        UUID REFERENCES habits(id) ON DELETE CASCADE NOT NULL,
  user_id         UUID REFERENCES users(id) ON DELETE CASCADE NOT NULL,
  validated_at    TIMESTAMPTZ NOT NULL,
  validated_date  DATE NOT NULL,  -- date locale du joueur (pas UTC)
  energy_earned   FLOAT NOT NULL DEFAULT 10.0,
  device_id       TEXT,           -- pour déduplication offline
  synced_at       TIMESTAMPTZ DEFAULT NOW(),
  UNIQUE(habit_id, validated_date, device_id) -- idempotence offline
);

-- Index performance
CREATE INDEX ON habit_validations(user_id, validated_date DESC);
CREATE INDEX ON habit_validations(habit_id, validated_date DESC);

-- RLS
ALTER TABLE habit_validations ENABLE ROW LEVEL SECURITY;
CREATE POLICY "validations: owner only"
  ON habit_validations FOR ALL
  USING (user_id = auth.uid());
```

### `characters`
```sql
CREATE TABLE characters (
  id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id         UUID REFERENCES users(id) ON DELETE CASCADE UNIQUE NOT NULL,
  energy          FLOAT DEFAULT 50.0 CHECK (energy >= 0 AND energy <= 100),
  level           INTEGER DEFAULT 1,
  xp              INTEGER DEFAULT 0,
  state           TEXT DEFAULT 'NORMAL', -- 'VIBRANT' | 'NORMAL' | 'FATIGUE' | 'EPUISE'
  current_streak  INTEGER DEFAULT 0,
  best_streak     INTEGER DEFAULT 0,
  last_updated    TIMESTAMPTZ DEFAULT NOW()
);

-- RLS
ALTER TABLE characters ENABLE ROW LEVEL SECURITY;
CREATE POLICY "characters: owner only"
  ON characters FOR ALL
  USING (user_id = auth.uid());
```

### `quests`
```sql
CREATE TABLE quests (
  id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id         UUID REFERENCES users(id) ON DELETE CASCADE NOT NULL,
  quest_id        TEXT NOT NULL,      -- ex: 'prologue', 'quest_1_1', 'quest_1_2'
  status          TEXT DEFAULT 'locked', -- 'locked' | 'active' | 'completed'
  unlocked_at     TIMESTAMPTZ,
  completed_at    TIMESTAMPTZ,
  dialogue_cache  JSONB,              -- Cache des dialogues GPT-4o générés
  created_at      TIMESTAMPTZ DEFAULT NOW()
);

-- RLS
ALTER TABLE quests ENABLE ROW LEVEL SECURITY;
CREATE POLICY "quests: owner only"
  ON quests FOR ALL
  USING (user_id = auth.uid());
```

### `sessions` (analytics)
```sql
CREATE TABLE sessions (
  id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id         UUID REFERENCES users(id) ON DELETE CASCADE NOT NULL,
  session_start   TIMESTAMPTZ DEFAULT NOW(),
  session_end     TIMESTAMPTZ,
  duration_seconds INTEGER,
  habits_validated INTEGER DEFAULT 0,
  platform        TEXT,  -- 'ios' | 'android'
  app_version     TEXT
);

-- RLS
ALTER TABLE sessions ENABLE ROW LEVEL SECURITY;
CREATE POLICY "sessions: owner only"
  ON sessions FOR ALL
  USING (user_id = auth.uid());
```

---

## Edge Functions Supabase (Deno)

### `POST /calculate-energy`
Recalcule l'énergie d'un personnage après un batch de validations synchronisées.
```typescript
// Logique : sum(energy_earned des 7 derniers jours) / 7 × 100
// Appelée par le client après sync offline
```

### `POST /check-quest-unlock`
Vérifie les conditions de déblocage de quêtes après validation.
```typescript
// Conditions : énergie > seuil ET streak > N jours
// Retourne les quêtes à débloquer
```

---

## Migrations (ordre d'exécution)

```
001_create_users.sql
002_create_habits.sql
003_create_habit_validations.sql
004_create_characters.sql
005_create_quests.sql
006_create_sessions.sql
007_rls_policies.sql
008_indexes.sql
009_edge_functions.sql
```

---

## Réplication Realtime

Tables activées pour Realtime (sync multi-appareils) :
- `habit_validations` — pour voir les validations sur un second device
- `characters` — pour sync instantanée de l'énergie
- `quests` — pour déblocage synchronisé
