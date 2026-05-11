-- Migration 006 : Table sessions (analytics)

CREATE TABLE IF NOT EXISTS public.sessions (
    id                UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id           UUID NOT NULL REFERENCES public.users(id) ON DELETE CASCADE,
    session_start     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    session_end       TIMESTAMPTZ,
    duration_seconds  INTEGER,
    habits_validated  INTEGER NOT NULL DEFAULT 0,
    platform          TEXT CHECK (platform IN ('ios', 'android', 'editor')),
    app_version       TEXT,
    created_at        TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS idx_sessions_user_start
    ON public.sessions(user_id, session_start DESC);

-- Vue analytics rétention (D1, D7, D30)
CREATE OR REPLACE VIEW public.retention_analytics AS
SELECT
    u.id AS user_id,
    u.created_at::DATE AS signup_date,
    MAX(s.session_start::DATE) AS last_session_date,
    COUNT(DISTINCT s.session_start::DATE) AS active_days,
    CASE
        WHEN MAX(s.session_start::DATE) >= u.created_at::DATE + 1 THEN TRUE
        ELSE FALSE
    END AS retained_d1,
    CASE
        WHEN MAX(s.session_start::DATE) >= u.created_at::DATE + 7 THEN TRUE
        ELSE FALSE
    END AS retained_d7,
    CASE
        WHEN MAX(s.session_start::DATE) >= u.created_at::DATE + 30 THEN TRUE
        ELSE FALSE
    END AS retained_d30
FROM public.users u
LEFT JOIN public.sessions s ON s.user_id = u.id
GROUP BY u.id, u.created_at;
