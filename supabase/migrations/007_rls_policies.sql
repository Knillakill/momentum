-- Migration 007 : Row Level Security — toutes les tables

-- ── users ─────────────────────────────────────────────────────────────────────
ALTER TABLE public.users ENABLE ROW LEVEL SECURITY;

CREATE POLICY "users: lecture propre profil"
    ON public.users FOR SELECT
    USING (id = auth.uid());

CREATE POLICY "users: modification propre profil"
    ON public.users FOR UPDATE
    USING (id = auth.uid());

-- ── habits ────────────────────────────────────────────────────────────────────
ALTER TABLE public.habits ENABLE ROW LEVEL SECURITY;

CREATE POLICY "habits: CRUD owner only"
    ON public.habits FOR ALL
    USING (user_id = auth.uid())
    WITH CHECK (user_id = auth.uid());

-- ── habit_validations ─────────────────────────────────────────────────────────
ALTER TABLE public.habit_validations ENABLE ROW LEVEL SECURITY;

CREATE POLICY "validations: INSERT own"
    ON public.habit_validations FOR INSERT
    WITH CHECK (user_id = auth.uid());

CREATE POLICY "validations: SELECT own"
    ON public.habit_validations FOR SELECT
    USING (user_id = auth.uid());

-- Pas de UPDATE/DELETE sur les validations (immuables par design)

-- ── characters ────────────────────────────────────────────────────────────────
ALTER TABLE public.characters ENABLE ROW LEVEL SECURITY;

CREATE POLICY "characters: CRUD owner only"
    ON public.characters FOR ALL
    USING (user_id = auth.uid())
    WITH CHECK (user_id = auth.uid());

-- ── quests ────────────────────────────────────────────────────────────────────
ALTER TABLE public.quests ENABLE ROW LEVEL SECURITY;

CREATE POLICY "quests: CRUD owner only"
    ON public.quests FOR ALL
    USING (user_id = auth.uid())
    WITH CHECK (user_id = auth.uid());

-- ── sessions ──────────────────────────────────────────────────────────────────
ALTER TABLE public.sessions ENABLE ROW LEVEL SECURITY;

CREATE POLICY "sessions: INSERT own"
    ON public.sessions FOR INSERT
    WITH CHECK (user_id = auth.uid());

CREATE POLICY "sessions: SELECT own"
    ON public.sessions FOR SELECT
    USING (user_id = auth.uid());

-- ── Test de sécurité (à exécuter en local avec supabase test) ─────────────────
-- L'utilisateur A ne doit jamais voir les données de l'utilisateur B.
-- Vérification : SELECT * FROM habits WHERE user_id != auth.uid() → 0 résultats
