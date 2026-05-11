-- Migration 004 : Table characters (1 par user)

CREATE TABLE IF NOT EXISTS public.characters (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id         UUID NOT NULL UNIQUE REFERENCES public.users(id) ON DELETE CASCADE,
    energy          FLOAT NOT NULL DEFAULT 50.0 CHECK (energy BETWEEN 0 AND 100),
    level           INTEGER NOT NULL DEFAULT 1 CHECK (level >= 1),
    xp              INTEGER NOT NULL DEFAULT 0 CHECK (xp >= 0),
    state           TEXT NOT NULL DEFAULT 'normal'
                    CHECK (state IN ('vibrant', 'normal', 'fatigue', 'epuise')),
    current_streak  INTEGER NOT NULL DEFAULT 0,
    best_streak     INTEGER NOT NULL DEFAULT 0,
    last_updated    TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Trigger : créer le personnage auto quand un user est créé
CREATE OR REPLACE FUNCTION public.handle_new_user_character()
RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO public.characters (user_id)
    VALUES (NEW.id)
    ON CONFLICT (user_id) DO NOTHING;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql SECURITY DEFINER;

DROP TRIGGER IF EXISTS on_user_created_character ON public.users;
CREATE TRIGGER on_user_created_character
    AFTER INSERT ON public.users
    FOR EACH ROW EXECUTE FUNCTION public.handle_new_user_character();

-- Vue : état complet d'un joueur (utile pour les analytics)
CREATE OR REPLACE VIEW public.player_state AS
SELECT
    u.id AS user_id,
    u.display_name,
    c.energy,
    c.level,
    c.xp,
    c.state,
    c.current_streak,
    c.best_streak,
    c.last_updated,
    (SELECT COUNT(*) FROM public.habits WHERE user_id = u.id AND is_active) AS active_habits
FROM public.users u
LEFT JOIN public.characters c ON c.user_id = u.id;
