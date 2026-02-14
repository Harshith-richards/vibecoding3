# Enterprise Architecture & Operations Blueprint

## SECTION 4 – BACKEND IMPLEMENTATION
- Solution: `backend/Platform.sln`
- Domain: `Tenant`, `Project`, `Money`, `ProjectStatus`
- Application: MediatR CQRS (`CreateProjectCommand`, `GetProjectsQuery`, `LoginCommand`)
- Validation: FluentValidation (`CreateProjectCommandValidator`)
- Infrastructure: EF Core SQL Server, ASP.NET Identity, JWT token service, Redis cache service, Hangfire recurring jobs
- API: versioning, controllers, SignalR hub, health checks, global exception middleware, Serilog

## SECTION 5 – FRONTEND IMPLEMENTATION
- Vite + TypeScript configured in `frontend/`
- Redux Toolkit auth slice + dark mode toggle state
- React Query provider wired in root
- Command center dashboard + TanStack data grid
- Document control module route
- SignalR client connection for risk alerts
- Responsive shell navigation and dark enterprise style

## SECTION 6 – DOCKER & DEPLOYMENT
- Backend runtime image (`infra/Dockerfile.backend`)
- Frontend static image (`infra/Dockerfile.frontend`)
- `docker-compose.yml` includes API, frontend, SQL Server, Redis, Nginx
- Reverse proxy and websocket upgrade in `infra/nginx/nginx.conf`
- CI/CD workflow in `infra/github/workflows/ci-cd.yml`

## SECTION 9 – MONITORING STRATEGY
- Application logs via Serilog -> centralized collector.
- Golden signals: latency, traffic, errors, saturation.
- Health checks endpoint for liveness/readiness gates.
- SQL wait stats, deadlock graphs, and plan cache telemetry.
- Business SLOs: project update freshness, dashboard staleness, alert propagation delay.

## SECTION 10 – DEVSECOPS PIPELINE
- Pull-request quality gates (build/lint/security scan).
- Signed container images + SBOM generation.
- Environment promotions: Dev -> QA -> Staging -> Prod with manual approvals.
- Secrets from vault-backed providers and short-lived credentials.
- Policy as code for infrastructure and runtime controls.
