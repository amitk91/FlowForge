# FlowForge - System Architecture

## Overview

FlowForge is an enterprise-grade workflow and task management platform built using microservices architecture on Azure. The platform enables users to create workflows, manage tasks through state transitions, handle approvals, track SLAs, and maintain comprehensive audit logs.

**Think: Jira + Approval Engine + Audit Trail**

## Architecture Diagram

```
React App (Vite)
     |
Azure Front Door
     |
Azure API Management
     |
-------------------------------------------------------
| Auth API | Task API | Workflow API | Audit API      |
|          |          |              | Notify Worker  |
-------------------------------------------------------
     |
Azure Service Bus
     |
Azure SQL / Redis
```

## Microservices

### 1. Auth API
**Purpose**: Authentication and authorization management

**Responsibilities**:
- User authentication with Entra ID
- JWT token generation and validation
- Role-based access control (RBAC)
- Policy-based authorization

**Tech Stack**:
- .NET 8 Web API
- Entra ID integration
- JWT authentication

**Learning Goals**:
- OAuth2 flows
- JWT validation
- Policy-based authorization
- Clean Architecture

---

### 2. Task API
**Purpose**: Core task management

**Responsibilities**:
- CRUD operations for tasks
- Task assignment and tracking
- Pagination, filtering, sorting
- Validation

**Tech Stack**:
- .NET 8 Web API
- FluentValidation
- Azure SQL

**Learning Goals**:
- RESTful API design
- Validation patterns
- Pagination strategies
- Clean Architecture

---

### 3. Workflow API
**Purpose**: Workflow orchestration and state management

**Responsibilities**:
- Workflow creation and configuration
- State machine management
- State transitions
- Business rule enforcement
- Approval chains

**Tech Stack**:
- .NET 8 Web API
- Domain-Driven Design
- Azure SQL

**Learning Goals**:
- State machines
- Domain modeling
- CQRS pattern
- Domain events

---

### 4. Audit API
**Purpose**: Immutable audit logging

**Responsibilities**:
- Record all system events
- Immutable log storage
- Query and reporting
- Compliance tracking

**Tech Stack**:
- .NET 8 Web API
- Event sourcing patterns
- Azure SQL

**Learning Goals**:
- Event sourcing
- Immutability
- Temporal queries
- Outbox pattern

---

### 5. Notification Worker
**Purpose**: Asynchronous notification processing

**Responsibilities**:
- Email notifications
- In-app alerts
- SLA breach detection
- Escalation handling
- Retry logic

**Tech Stack**:
- .NET 8 Worker Service
- Azure Service Bus
- Background processing

**Learning Goals**:
- Queue-based processing
- Retry patterns
- Dead-letter handling
- Idempotency
- Background workers

---

## Cross-Cutting Concerns

### Authentication & Authorization
- **Provider**: Entra ID / Entra External ID
- **Pattern**: OAuth2 / OpenID Connect
- **Token Type**: JWT
- **Validation**: API Management gateway + individual services

### Security
- Managed Identity for Azure service authentication
- Key Vault for secrets management
- Zero-trust security model
- API Management policies
- WAF integration

### Observability
- **Monitoring**: Application Insights
- **Logging**: Structured logging with correlation IDs
- **Tracing**: Distributed tracing
- **Metrics**: Custom metrics and dashboards
- **Health Checks**: Liveness and readiness probes

### Resilience
- Retry policies with Polly
- Circuit breakers
- Rate limiting
- Timeout policies
- Bulkhead isolation

### Performance
- Redis caching
- Response caching
- Query optimization
- Connection pooling
- Async/await patterns

---

## Data Architecture

### Azure SQL Database
**Purpose**: Primary data store for relational data

**Databases**:
- `FlowForge.Auth` - Users, roles, permissions
- `FlowForge.Tasks` - Tasks and assignments
- `FlowForge.Workflows` - Workflow definitions and instances
- `FlowForge.Audit` - Audit logs

### Redis Cache
**Purpose**: Distributed caching layer

**Usage**:
- Session state
- Frequently accessed data
- API response caching
- Rate limiting counters

### Azure Service Bus
**Purpose**: Asynchronous messaging

**Topics/Queues**:
- `task-events` - Task lifecycle events
- `workflow-events` - Workflow state changes
- `notifications` - Notification requests
- `audit-events` - Audit log events

---

## API Management Policies

### Rate Limiting
- Global rate limits per subscription
- Per-user rate limits
- Throttling policies

### Security
- JWT validation
- API key validation
- IP filtering
- CORS policies

### Transformation
- Request/response transformation
- Header manipulation
- Protocol translation

---

## Deployment Model

### App Service Plan
- **Tier**: Standard or Premium
- **OS**: Linux
- **Runtime**: .NET 8

### Deployment Strategy
- Blue-green deployments
- Health check validation
- Automatic rollback on failure

### Scaling
- Horizontal scaling (scale-out)
- Auto-scale rules based on:
  - CPU utilization
  - Memory usage
  - HTTP queue length
  - Custom metrics

---

## Technology Stack

### Backend
- .NET 8 Web API
- C# 12
- Entity Framework Core
- FluentValidation
- MediatR (CQRS)
- Polly (resilience)
- Serilog (logging)

### Frontend
- React 18
- Vite
- TypeScript
- React Query (data fetching)
- Zustand/Redux (state management)
- MSAL (authentication)
- React Router

### Infrastructure
- Azure App Service
- Azure Front Door
- Azure API Management
- Azure Service Bus
- Azure SQL Database
- Azure Redis Cache
- Azure Key Vault
- Application Insights
- Log Analytics

### DevOps (Future)
- GitHub Actions
- Bicep/Terraform
- Azure CLI

---

## Design Principles

### Clean Architecture
Each service follows Clean Architecture:
```
API Layer (Controllers)
    ↓
Application Layer (Use Cases, CQRS)
    ↓
Domain Layer (Entities, Business Logic)
    ↓
Infrastructure Layer (Data Access, External Services)
```

### Domain-Driven Design
- Bounded contexts per service
- Aggregate roots
- Value objects
- Domain events

### Microservices Patterns
- API Gateway (APIM)
- Service discovery
- Circuit breaker
- Retry pattern
- Bulkhead isolation
- Event-driven architecture
- Saga pattern for distributed transactions

---

## Security Architecture

### Zero Trust Model
- No implicit trust
- Verify explicitly
- Least privilege access
- Assume breach

### Authentication Flow
1. User authenticates with Entra ID
2. Receives JWT token
3. Token validated at API Management
4. Token passed to downstream services
5. Services validate token claims

### Authorization Layers
1. API Management policies
2. ASP.NET Core authorization
3. Row-level security (database)

---

## Monitoring & Observability

### Key Metrics
- Request rate (requests/sec)
- Error rate (%)
- Response time (P50, P95, P99)
- Availability (%)
- Queue depth
- Cache hit ratio

### Alerts
- High error rate
- Slow response times
- Queue backlog
- Service unavailability
- Security events

### Dashboards
- Service health overview
- API performance
- User activity
- Business metrics
- Infrastructure utilization

---

## Future Enhancements

### Phase 7+
- Search service (Azure Cognitive Search)
- Real-time updates (SignalR)
- File attachments (Azure Blob Storage)
- Advanced analytics (Power BI)
- Mobile app
- Multi-tenancy
