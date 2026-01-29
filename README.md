# FlowForge

**Enterprise Workflow & Task Management Platform**

A comprehensive learning project demonstrating production-grade microservices architecture using .NET 8 and React, deployed on Azure.

---

## 🎯 Project Vision

FlowForge is a **learning-focused** enterprise application that combines:
- **Jira-style task management**
- **Approval engine with state machines**
- **Comprehensive audit trails**

Built to master real-world skills in .NET, React, and Azure cloud architecture.

---

## 🏗️ Architecture Overview

```
React (Vite + TypeScript)
         ↓
Azure Front Door
         ↓
Azure API Management
         ↓
┌────────────────────────────────────────┐
│ Auth API │ Task API │ Workflow API    │
│ Audit API │ Notification Worker       │
└────────────────────────────────────────┘
         ↓
Azure Service Bus
         ↓
Azure SQL + Redis Cache
```

### Microservices

| Service | Purpose | Port (Local) |
|---------|---------|--------------|
| **Auth API** | Authentication, JWT, roles | 5001 |
| **Task API** | Task CRUD, assignment | 5002 |
| **Workflow API** | State machines, approvals | 5003 |
| **Audit API** | Immutable event logs | 5004 |
| **Notify Worker** | Async notifications, SLA checks | N/A |

---

## 🛠️ Technology Stack

### Backend
- **.NET 8** - Web APIs and Worker Services
- **C# 12** - Latest language features
- **Entity Framework Core** - ORM
- **FluentValidation** - Request validation
- **MediatR** - CQRS implementation
- **Polly** - Resilience patterns
- **Serilog** - Structured logging

### Frontend
- **React 18** - UI framework
- **TypeScript** - Type safety
- **Vite** - Build tool
- **React Query** - Data fetching
- **Zustand** - State management
- **MSAL** - Azure AD authentication
- **React Router** - Navigation

### Azure Services
- **App Service** - Hosting
- **API Management** - API gateway
- **Service Bus** - Messaging
- **SQL Database** - Relational storage
- **Redis Cache** - Distributed cache
- **Key Vault** - Secrets management
- **Application Insights** - Observability
- **Front Door** - CDN + WAF
- **Entra ID** - Authentication

---

## 📚 What You'll Learn

### .NET Skills
✅ Clean Architecture per service  
✅ Dependency Injection patterns  
✅ Middleware and filters  
✅ FluentValidation  
✅ Async/await at scale  
✅ Background workers  
✅ Azure Service Bus integration  
✅ Polly (retry, circuit breaker)  
✅ Rate limiting  
✅ API versioning  
✅ Domain events  
✅ Outbox pattern  
✅ Idempotency  
✅ CQRS with MediatR  

### React Skills
✅ Component architecture  
✅ Custom hooks  
✅ Form handling & validation  
✅ React Query for data fetching  
✅ Global state management  
✅ Protected routes  
✅ Role-based UI  
✅ Error boundaries  
✅ Performance optimization  
✅ MSAL authentication  

### Azure & DevOps
✅ Microservices deployment  
✅ API Management policies  
✅ Service Bus patterns  
✅ Managed Identity  
✅ Key Vault integration  
✅ Application Insights  
✅ Distributed tracing  
✅ Auto-scaling  
✅ CI/CD (future phases)  

---

## 📁 Repository Structure

```
flowforge/
├── frontend/
│   └── web-app/              # React + Vite application
├── services/
│   ├── auth-api/             # Authentication service
│   ├── task-api/             # Task management service
│   ├── workflow-api/         # Workflow engine
│   ├── audit-api/            # Audit logging service
│   └── notify-worker/        # Background notification processor
├── docs/
│   ├── architecture.md       # System architecture details
│   ├── roadmap.md           # Phase-by-phase implementation plan
│   └── runbooks.md          # Operational procedures
└── README.md                # This file
```

---

## 🚀 Getting Started

### Prerequisites

- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 20+** - [Download](https://nodejs.org/)
- **Azure Subscription** - [Free account](https://azure.microsoft.com/free/)
- **Visual Studio Code** or **Visual Studio 2022**
- **Azure CLI** - [Install](https://learn.microsoft.com/cli/azure/install-azure-cli)
- **SQL Server** (local) or **Azure SQL Database**

### Local Development Setup

#### 1. Clone the repository
```bash
git clone <your-repo-url>
cd FlowForge
```

#### 2. Set up Azure resources (Phase 1)
```bash
# Login to Azure
az login

# Create resource group
az group create --name rg-flowforge-dev --location eastus

# Create SQL Database
az sql server create --name sql-flowforge-dev --resource-group rg-flowforge-dev --location eastus --admin-user sqladmin --admin-password <YourPassword>
az sql db create --name flowforge-db --server sql-flowforge-dev --resource-group rg-flowforge-dev --service-objective S0
```

#### 3. Configure local secrets
```bash
cd services/auth-api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-connection-string>"
dotnet user-secrets set "AzureAd:ClientId" "<your-client-id>"
dotnet user-secrets set "AzureAd:TenantId" "<your-tenant-id>"
```

#### 4. Run Auth API
```bash
cd services/auth-api
dotnet restore
dotnet ef database update
dotnet run
```

#### 5. Run React app
```bash
cd frontend/web-app
npm install
npm run dev
```

---

## 📖 Documentation

- **[Functional Requirements](docs/functional-requirements.md)** - Complete feature specifications with acceptance criteria
- **[API Design](docs/api-design.md)** - RESTful API endpoints and contracts
- **[Architecture Guide](docs/architecture.md)** - Detailed system architecture
- **[Roadmap](docs/roadmap.md)** - Phase-by-phase implementation plan
- **[Architecture Decisions](docs/decisions.md)** - ADR log
- **[Runbooks](docs/runbooks.md)** - Operational procedures

---

## 🗺️ Implementation Phases

### Phase 1 - Foundation (Week 1)
- ✅ Auth API with Entra ID
- ✅ React app with MSAL
- ✅ Clean Architecture
- ✅ Azure deployment

### Phase 2 - Core Services (Week 2)
- Task API with CRUD
- Workflow API with state machine
- Validation & error handling
- React forms & API integration

### Phase 3 - Async & Events (Week 3)
- Azure Service Bus
- Notification Worker
- Domain events
- Outbox pattern

### Phase 4 - Security (Week 4)
- API Management
- Rate limiting
- Managed Identity
- WAF integration

### Phase 5 - Observability (Week 5)
- Application Insights
- Distributed tracing
- Health checks
- Dashboards & alerts

### Phase 6 - Performance (Week 6)
- Redis caching
- Polly resilience
- Load testing
- Auto-scaling

---

## 🏃 Current Phase

**Phase 1 - Foundation**

See [Roadmap](docs/roadmap.md) for detailed tasks and learning objectives.

---

## 🧪 Testing Strategy

### Unit Tests
- xUnit for .NET services
- Jest/Vitest for React components

### Integration Tests
- WebApplicationFactory for API testing
- Testcontainers for database

### Load Tests
- k6 for performance testing

### E2E Tests
- Playwright (future phase)

---

## 📊 Key Features

### Core Features (Phase 1-2)
- ✅ User authentication with Entra ID
- ✅ Role-based access control (Admin/Manager/User)
- ✅ Task CRUD with validation
- ✅ Workflow state machines
- ✅ Status transitions with rules
- ✅ Task comments and reassignment
- ✅ Comprehensive audit trail

### Advanced Features (Phase 3-4)
- ⏳ Approval workflows
- ⏳ SLA tracking and breach detection
- ⏳ Automatic escalations
- ⏳ Asynchronous notifications
- ⏳ Advanced search and filtering
- ⏳ Management reporting

### Enterprise Features (Phase 5-6)
- ⏳ Bulk task operations
- ⏳ Report exports (CSV)
- ⏳ Real-time dashboards
- ⏳ Performance optimization
- ⏳ Advanced security policies

---

## 🎓 Learning Resources

### Official Documentation
- [.NET Documentation](https://learn.microsoft.com/dotnet/)
- [React Documentation](https://react.dev/)
- [Azure Documentation](https://learn.microsoft.com/azure/)

### Architecture Patterns
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Azure Architecture Center](https://learn.microsoft.com/azure/architecture/)
- [Microservices Patterns](https://microservices.io/patterns/)

### Best Practices
- [Azure Well-Architected Framework](https://learn.microsoft.com/azure/well-architected/)
- [.NET Microservices Guide](https://learn.microsoft.com/dotnet/architecture/microservices/)

---

## 💰 Estimated Azure Costs

### Development Environment (per month)
- App Service (Basic B1): ~$13
- Azure SQL (S0): ~$15
- Redis Cache (Basic C0): ~$16
- Service Bus (Basic): ~$0.05
- API Management (Consumption): Pay-per-use (~$3-5)
- Application Insights: Free tier (5GB)

**Total: ~$50-60/month**

💡 **Tip**: Use [Azure Cost Calculator](https://azure.microsoft.com/pricing/calculator/) and set budget alerts.

---

## 🤝 Contributing

This is a personal learning project, but feedback and suggestions are welcome!

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

---

## 📝 License

This project is for educational purposes. Feel free to use it for your own learning.

---

## 🎯 Success Metrics

Track your learning progress:

- [ ] Can explain Clean Architecture
- [ ] Can implement JWT authentication
- [ ] Can design RESTful APIs
- [ ] Can use async/await correctly
- [ ] Can implement event-driven patterns
- [ ] Can configure Azure services
- [ ] Can optimize performance
- [ ] Can troubleshoot with Application Insights
- [ ] Can implement resilience patterns
- [ ] Can build production-ready React apps

---

## 📧 Questions?

Document your learnings and challenges in the [docs/decisions.md](docs/decisions.md) file (coming soon).

---

**Happy Learning! 🚀**

Build it. Break it. Learn from it. Repeat.
