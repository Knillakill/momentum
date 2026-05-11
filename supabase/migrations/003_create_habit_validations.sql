-- Migration 003 : Table habit_validations

CREATE TABLE IF NOT EXISTS public.habit_validations (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    habit_id        UUID NOT NULL REFERENCES public.habits(id) ON DELETE CASCADE,
    user_id         UUID NOT NULL REFERENCES public.users(id) ON DELETE CASCADE,
    validated_at    TIMESTAMPTZ NOT NULL,
    validated_date  DATE NOT NULL,
    energy_earned   FLOAT NOT NULL DEFAULT 10.0 CHECK (energy_earned >= 0),
    device_id       TEXT NOT NULL DEFAULT 'unknown',
    synced_at       TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    -- Idempotence : une seule validation par habitude par jour par device
    CONSTRAINT uq_habit_date_device UNIQUE (habit_id, validated_date, device_id)
);

-- Index performance (requêtes fréquentes : historique par user + date)
CREATE INDEX IF NOT EXISTS idx_validations_user_date
    ON public.habit_validations(user_id, validated_date DESC);

CREATE INDEX IF NOT EXISTS idx_validations_habit_date
    ON public.habit_validations(habit_id, validated_date DESC);

-- Vue : streaks par habitude (utilisée par edge functions)
CREATE OR REPLACE VIEW public.habit_streaks AS
SELECT
    habit_id,
    user_id,
    COUNT(*) AS total_validations,
    MAX(validated_date) AS last_validated,
    -- Streak consécutif : calculé côté edge function pour performance
    0 AS current_streak
FROM public.habit_validations
GROUP BY habit_id, user_id;
