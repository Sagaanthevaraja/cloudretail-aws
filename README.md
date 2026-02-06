# CloudRetail - AWS Vue.js .NET E-Commerce Platform

A modern, cloud-native e-commerce platform built with **Vue.js 3**, **ASP.NET Core 8**, and **Amazon Web Services (AWS)**. This project demonstrates enterprise-grade microservices architecture with a focus on scalability, resilience, and observability.

## 🎨 Visual Design

This platform features a **dark purple and teal gradient theme** with a modern, professional aesthetic - distinctly different from similar platforms using light blue themes.

- **Primary Color**: Purple (#a855f7)
- **Secondary Color**: Teal (#14b8a6)
- **Background**: Dark gradient (#151321 to #0f172a)

## 📋 Assignment Requirements Implementation

### Requirement 1: Role-Based Access Control (RBAC)
- **Location**: `services/IdentityService/`
- **Implementation**: ASP.NET Core Identity with JWT authentication
- **Features**:
  - Three roles: Admin, Customer, Guest
  - Claims-based authorization policies
  - Secure password hashing with BCrypt
  - Token refresh mechanism

### Requirement 2: Circuit Breaker Pattern
- **Location**: `services/ApiManagement/Middleware/CircuitBreakerMiddleware.cs`
- **Implementation**: Polly library with configurable thresholds
- **Features**:
  - Configurable failure thresholds (5 failures default)
  - Break duration: 30 seconds
  - Half-open state for recovery testing
  - Telemetry integration for monitoring

### Requirement 3: API Versioning Strategy
- **Location**: `services/ApiManagement/Middleware/ApiVersioningMiddleware.cs`
- **Implementation**: Multiple versioning strategies
- **Strategies Supported**:
  - URL Path: `/api/v1/products`
  - Header: `X-Api-Version: 2.0`
  - Query String: `?api-version=1.0`
- **Backward Compatibility**: Default to v1.0

### Requirement 4: Distributed Tracing with OpenTelemetry
- **Location**: All service `Program.cs` files
- **Implementation**: OpenTelemetry SDK with OTLP exporter
- **Features**:
  - Trace correlation across services
  - Custom spans for business operations
  - Metrics collection (CPU, memory, request latency)
  - Integration with Jaeger/Zipkin

### Requirement 5: Event-Driven Architecture
- **Location**: `services/*/Services/EventPublisher.cs`
- **Implementation**: Amazon SNS/SQS
- **Event Types**:
  - `cart-events`: CartUpdated, CartAbandoned, CheckoutInitiated
  - `order-events`: OrderCompleted, OrderFailed, OrderStatusChanged
  - `fulfillment-events`: ShipmentCreated, ShipmentStatusChanged, PackageDelivered

### Requirement 6: Saga Pattern for Distributed Transactions
- **Location**: `services/TransactionService/Saga/`
- **Implementation**: Orchestration-based Saga
- **Files**:
  - `OrderSagaOrchestrator.cs`: Main orchestrator
  - `SagaInterfaces.cs`: Service contracts
  - `SagaParticipants.cs`: Service implementations
- **Steps**:
  1. Reserve Inventory
  2. Authorize Payment
  3. Capture Payment
  4. Confirm Order
  5. Create Shipment
  6. Send Notifications
- **Compensation**: Automatic rollback on failure

### Requirement 7: Serverless with AWS Lambda
- **Location**: `functions/CloudRetailFunctions/`
- **Implementation**: .NET 8 Lambda Runtime
- **Functions**:
  - `OrderFunctions`: Process order events, daily reports
  - `FulfillmentFunctions`: Shipment notifications
  - `CartFunctions`: Abandoned cart reminders, cleanup
- **Triggers**: SQS, EventBridge, API Gateway

### Requirement 8: Amazon Elastic Kubernetes Service (EKS) with HPA
- **Location**: `kubernetes/`
- **Implementation**: Kubernetes manifests with autoscaling
- **Features**:
  - Horizontal Pod Autoscaler (HPA) for all services
  - CPU/Memory-based scaling (70% threshold)
  - Min 2 replicas, Max 6-10 replicas
  - Ingress with TLS termination
  - Resource limits and requests

### Requirement 9: AWS CloudWatch & X-Ray
- **Location**: All services + `infrastructure/main.bicep`
- **Implementation**: AWS X-Ray OpenTelemetry Exporter
- **Features**:
  - End-to-end distributed tracing
  - Custom metrics and KPIs
  - Live metrics streaming
  - Service map visualization
  - Smart detection alerts

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                        Vue.js 3 Frontend                        │
│              (Vite + Pinia + Vue Router + SCSS)                 │
└─────────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                    API Gateway (Ocelot)                         │
│        Circuit Breaker • Rate Limiting • API Versioning         │
└─────────────────────────────────────────────────────────────────┘
                                │
        ┌───────────────────────┼───────────────────────┐
        ▼                       ▼                       ▼
┌───────────────┐       ┌───────────────┐       ┌───────────────┐
│   Identity    │       │   Catalog     │       │  Shopping     │
│   Service     │       │   Service     │       │  Cart Service │
│  (SQL + JWT)  │       │  (SQL Server) │       │   (Redis)     │
└───────────────┘       └───────────────┘       └───────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                    Transaction Service                          │
│              Saga Orchestrator • Order Processing               │
└─────────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                   Fulfillment Service                           │
│          Shipments • Tracking • Notifications                   │
└─────────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                 Amazon SNS/SQS                                  │
│           Topics: order-events, cart-events, fulfillment        │
└─────────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                   AWS Lambda                                    │
│     Order Processing • Notifications • Abandoned Cart           │
└─────────────────────────────────────────────────────────────────┘
```

## 🚀 Getting Started

### Prerequisites
- Node.js 18+
- .NET 8 SDK
- Docker Desktop
- AWS CLI (for deployment)

### Local Development

1. **Clone the repository**
```bash
git clone https://github.com/your-org/cloudretail-aws.git
cd cloudretail-aws
```

2. **Start infrastructure with Docker Compose**
```bash
docker-compose up -d sqlserver redis
```

3. **Run backend services**
```bash
# API Gateway
cd services/ApiManagement && dotnet run

# Other services (in separate terminals)
cd services/CatalogService && dotnet run
cd services/ShoppingCartService && dotnet run
cd services/TransactionService && dotnet run
cd services/FulfillmentService && dotnet run
```

4. **Run frontend**
```bash
cd frontend
npm install
npm run dev
```

5. **Access the application**
- Frontend: http://localhost:5173
- API Gateway: http://localhost:5000
- Swagger UI: http://localhost:5000/swagger

### Docker Compose (Full Stack)
```bash
docker-compose up --build
```

## 📁 Project Structure

```
Project2-Azure-Vue-DotNet/
├── frontend/                    # Vue.js 3 Frontend
│   ├── src/
│   │   ├── components/          # Reusable components
│   │   ├── views/               # Page components
│   │   ├── stores/              # Pinia state management
│   │   ├── services/            # API services
│   │   ├── router/              # Vue Router config
│   │   └── styles/              # SCSS styles
│   └── Dockerfile
├── services/                    # .NET Microservices
│   ├── ApiManagement/           # API Gateway (Ocelot)
│   ├── CatalogService/          # Product catalog
│   ├── ShoppingCartService/     # Redis-backed cart
│   ├── TransactionService/      # Order processing + Saga
│   ├── FulfillmentService/      # Shipping & tracking
│   └── IdentityService/         # Authentication
├── functions/                   # AWS Lambda Functions
│   └── CloudRetailFunctions/
├── kubernetes/                  # K8s manifests
│   ├── base/
│   ├── services/
│   └── ingress/
├── infrastructure/              # Bicep templates
│   ├── main.bicep
│   └── modules/
└── docker-compose.yml
```

## 🔧 Technology Stack

### Frontend
- **Vue.js 3.4** with Composition API
- **Vite 5.2** for fast builds
- **Pinia 2.1** for state management
- **Vue Router 4.3** for navigation
- **SCSS** for styling
- **Chart.js** for analytics

### Backend
- **ASP.NET Core 8**
- **Entity Framework Core 8**
- **Ocelot** for API Gateway
- **Polly** for resilience patterns
- **OpenTelemetry** for tracing

### AWS Services
- Amazon Elastic Kubernetes Service (EKS)
- Amazon RDS for SQL Server
- Amazon ElastiCache for Redis
- Amazon SNS/SQS
- AWS Lambda
- AWS CloudWatch & X-Ray
- Amazon ECR
- AWS Secrets Manager

---

**Built with  using Vue.js, .NET, and Amazon Web Services**
API documentation available at: `/docs/api-specs/swagger.json`

### Testing
```bash
# Run unit tests
dotnet test

# Run integration tests
dotnet test --filter Category=Integration

# Run load tests
k6 run tests/load/scenarios.js
```

### Unique Features of Project 
- Entity Framework Core with migrations
- Amazon Cognito integration
- CQRS with MediatR
- Amazon SNS/SQS messaging
- SignalR for real-time updates
- SQL Server temporal tables for audit
- Amazon API Gateway policies
- AWS Lambda for serverless tasks
