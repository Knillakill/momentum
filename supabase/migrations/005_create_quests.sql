-- Migration 005 : Table quests

CREATE TABLE IF NOT EXISTS public.quests (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id         UUID NOT NULL REFERENCES public.users(id) ON DELETE CASCADE,
    quest_id        TEXT NOT NULL,
    status          TEXT NOT NULL DEFAULT 'locked'
                    CHECK (status IN ('locked', 'active', 'completed')),
    unlocked_at     TIMESTAMPTZ,
    completed_at    TIMESTAMPTZ,
    dialogue_cache  JSONB,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT uq_user_quest UNIQUE (user_id, quest_id)
);

CREATE INDEX IF NOT EXISTS idx_quests_user_status
    ON public.quests(user_id, status);

-- Données initiales : prologue verrouillé pour tout nouveau joueur
-- (inséré via trigger sur characters)
CREATE OR REPLACE FUNCTION public.init_player_quests()
RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO public.quests (user_id, quest_id, status)
    VALUES
        (NEW.user_id, 'prologue', 'locked'),
        (NEW.user_id, 'quest_1_1', 'locked'),
        (NEW.user_id, 'quest_1_2', 'locked'),
        (NEW.user_id, 'quest_1_3', 'locked')
    ON CONFLICT (user_id, quest_id) DO NOTHING;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql SECURITY DEFINER;

DROP TRIGGER IF EXISTS on_character_created_quests ON public.characters;
CREATE TRIGGER on_character_created_quests
    AFTER INSERT ON public.characters
    FOR EACH ROW EXECUTE FUNCTION public.init_player_quests();
