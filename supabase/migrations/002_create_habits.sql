-- Migration 002 : Table habits

CREATE TABLE IF NOT EXISTS public.habits (
    id            UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id       UUID NOT NULL REFERENCES public.users(id) ON DELETE CASCADE,
    name          TEXT NOT NULL CHECK (length(name) BETWEEN 1 AND 50),
    icon          TEXT NOT NULL DEFAULT 'default',
    frequency     TEXT NOT NULL DEFAULT 'daily' CHECK (frequency IN ('daily', 'weekly')),
    days_of_week  INTEGER[] NOT NULL DEFAULT '{1,2,3,4,5,6,7}',
    time_of_day   TEXT NOT NULL DEFAULT 'anytime'
                  CHECK (time_of_day IN ('morning', 'afternoon', 'evening', 'anytime')),
    energy_value  FLOAT NOT NULL DEFAULT 10.0 CHECK (energy_value BETWEEN 1 AND 50),
    is_active     BOOLEAN NOT NULL DEFAULT TRUE,
    sort_order    INTEGER NOT NULL DEFAULT 0,
    created_at    TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Index performance
CREATE INDEX IF NOT EXISTS idx_habits_user_active
    ON public.habits(user_id, is_active);

-- Contrainte : max 5 habitudes actives par user (free tier)
CREATE OR REPLACE FUNCTION check_habit_limit()
RETURNS TRIGGER AS $$
DECLARE
    habit_count INTEGER;
BEGIN
    IF NEW.is_active = TRUE THEN
        SELECT COUNT(*) INTO habit_count
        FROM public.habits
        WHERE user_id = NEW.user_id
          AND is_active = TRUE
          AND id != COALESCE(NEW.id, '00000000-0000-0000-0000-000000000000'::UUID);

        IF habit_count >= 5 THEN
            RAISE EXCEPTION 'habit_limit_reached'
                USING HINT = 'Upgrade to unlock unlimited habits';
        END IF;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER enforce_habit_limit
    BEFORE INSERT OR UPDATE ON public.habits
    FOR EACH ROW EXECUTE FUNCTION check_habit_limit();

CREATE TRIGGER habits_updated_at
    BEFORE UPDATE ON public.habits
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();
