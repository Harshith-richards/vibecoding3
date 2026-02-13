# Global Multi-Region Digital Engineering Platform

## SECTION 1 – ENTERPRISE README

### Overview
This platform is a multi-tenant Digital Engineering ERP + BIM Command + Project Intelligence system for global EPC programs. It supports strict tenant isolation, regional data governance, CQRS-driven transactional scale, and executive-grade operational analytics.

### System capabilities
- Multi-tenant organization engine with regional partitioning.
- Mega project lifecycle management (tender to close-out).
- BIM/document command center with revisions, RFI/submittals, and transmittals.
- Procurement, finance, HR/resource and audit/compliance control planes.
- Real-time alerts via SignalR, async orchestration via Hangfire, and distributed caching with Redis.

### Tech stack reasoning
- **.NET 8 + Clean Architecture + DDD + CQRS** for boundary discipline and high-change maintainability.
- **SQL Server Enterprise** for partitioning, temporal tables, RLS, and encrypted columns.
- **React + TypeScript + Redux Toolkit + React Query** for scalable front-end state and data sync.
- **Docker + Nginx + CI/CD** for deterministic deployments and environment segregation.

### Deployment instructions
1. Configure `.env` for dev/qa/stage/prod values.
2. Start stack using `docker compose up -d --build`.
3. Run SQL scripts in `database/` (schema, security, seed, procedures).
4. Access:
   - API: `http://localhost:8080/api/v1`
   - Frontend: `http://localhost`
   - Hangfire: `http://localhost:8080/jobs`

### Scaling explanation
- Stateless API pods scale horizontally behind Nginx/K8s ingress.
- SQL Server scale-up + read replicas; tenant/region partitioning for throughput.
- Redis absorbs read bursts and hot dashboards.
- Background jobs isolated to worker pools.

## SECTION 2 – ENTERPRISE ARCHITECTURE

### Clean Architecture diagram explanation
- **Domain**: entities, value objects, invariants.
- **Application**: CQRS handlers, validators, use-case orchestration.
- **Infrastructure**: EF Core, Identity, Redis, Hangfire, SQL integrations.
- **API**: versioned endpoints, authz, SignalR, middleware, health.

### Layer responsibilities
- Domain: business rules only.
- Application: transaction scripts over domain model.
- Infrastructure: external concerns.
- Presentation/API: protocol adaptation and contracts.

### Security architecture
- JWT access tokens + refresh tokens.
- Policy-based authorization (`Project.Read`) using tenant claim.
- Row-level security in SQL using session context tenant key.
- Centralized audit logs and immutable temporal histories.

### Data flow
1. Client calls API with JWT.
2. API authorizes and dispatches command/query via MediatR.
3. Handler uses `IApplicationDbContext` abstraction.
4. Infrastructure persists to SQL Server and emits cache/event updates.

### CQRS flow
- Commands mutate write model (`CreateProjectCommand`).
- Queries read projection-friendly datasets (`GetProjectsQuery`).
- Independent scaling for read-heavy executive dashboards.

### Event-driven explanation
- SignalR push for risk alerts.
- Hangfire schedules recurring intelligence jobs.
- Platform prepared for outbox/event-bus evolution.

## SECTION 7 – PERFORMANCE ENGINEERING
- Composite indexes on tenant, status, schedule, and financial dimensions.
- Cache-first strategy for dashboard aggregates and project lists.
- Query plan baselining + automatic regression detection.
- Horizontal API scaling with sticky-free session model.
- End-to-end observability with metrics/logs/traces.

## SECTION 8 – DISASTER RECOVERY PLAN
- Full + differential + log backups with tested restore drills.
- Multi-region warm standby with async replication.
- Defined RTO/RPO tiers by module criticality.
- IaC-driven recovery runbooks and automated health gates.
