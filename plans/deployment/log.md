# Deployment Change Log

## 2026-08-22
- Created `plans/deployment/` folder (new, extending the back-end/front-end convention in `AGENTS.md` since Docker/infra spans both sides) and initial deployment plan (`plans/deployment/plan.md`) covering backend/frontend Dockerfiles, docker-compose service design (postgres, api, frontend, aspire-dashboard), migration strategy, rollout steps, and health checks/restart policies.
- No implementation performed yet — planning only, as part of the 3-day build-out plan (Day 3 scope).
