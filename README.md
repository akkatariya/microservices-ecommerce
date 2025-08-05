# eCommerce Microservices Architecture

A production-grade eCommerce platform built with .NET 8 microservices architecture, featuring JWT authentication, API Gateway, comprehensive observability, and containerization.

## 🏗️ Architecture Overview

### Services
- **API Gateway** (Port 5000) - Ocelot-based gateway with JWT authentication
- **Identity Service** (Port 5001) - JWT-based authentication and user management
- **Catalog Service** (Port 5002) - Product catalog management with authorization
- **Cart Service** (Port 5003) - Shopping cart management with user-specific carts

### Infrastructure Components
- **SQL Server** - Primary database for all services
- **Redis** - Distributed caching and session storage
- **RabbitMQ** - Message broker for event-driven communication
- **Elasticsearch + Kibana** - Centralized logging and log visualization
- **Prometheus + Grafana** - Metrics collection and monitoring dashboards

### Shared Infrastructure
- **JWT Authentication** - Centralized authentication across all services
- **Structured Logging** - Serilog with JSON formatting
- **Health Checks** - Comprehensive health monitoring
- **Resilience Patterns** - Circuit breaker, retry policies, timeout handling
- **Global Exception Handling** - Consistent error responses

## 🚀 Getting Started

### Prerequisites
- Docker and Docker Compose
- .NET 8 SDK (for local development)
- Visual Studio 2022 or VS Code

### Quick Start with Docker Compose

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd ecommerce-microservices
   ```

2. **Start the complete stack**
   ```bash
   docker-compose up -d
   ```

3. **Access the services**
   - API Gateway: http://localhost:5000
   - Identity Service: http://localhost:5001
   - Catalog Service: http://localhost:5002
   - Cart Service: http://localhost:5003
   - RabbitMQ Management: http://localhost:15672 (admin/admin123)
   - Kibana: http://localhost:5601
   - Prometheus: http://localhost:9090
   - Grafana: http://localhost:3000 (admin/admin123)

### Local Development Setup

1. **Start infrastructure services only**
   ```bash
   docker-compose up -d sqlserver redis rabbitmq elasticsearch kibana prometheus grafana
   ```

2. **Run services locally**
   ```bash
   # Terminal 1 - Identity Service
   cd src/Services/IdentityService
   dotnet run

   # Terminal 2 - Catalog Service
   cd src/Services/CatalogService
   dotnet run

   # Terminal 3 - Cart Service
   cd src/Services/CartService
   dotnet run

   # Terminal 4 - API Gateway
   cd src/Services/ApiGateway
   dotnet run
   ```

## 📊 Monitoring and Observability

### Health Checks
Each service exposes health check endpoints:
- `/health` - Overall health status
- `/health/live` - Liveness probe
- `/health/ready` - Readiness probe

### Structured Logging
All services use Serilog with structured JSON logging:
- Console output for development
- File logging with daily rotation
- Elasticsearch integration for centralized logging

### Metrics
Prometheus metrics are exposed at `/metrics` endpoint for each service.

### Distributed Tracing
Correlation IDs are automatically added to all logs for request tracing.

## 🔐 Security Features

### JWT Authentication
- Centralized JWT token validation
- Configurable token expiration
- Secure token signing with HMAC-SHA256
- Automatic token expiration handling

### API Security
- HTTPS enforcement in production
- CORS policies
- Request/response validation
- Security headers middleware

### Container Security
- Non-root user execution
- Multi-stage Docker builds
- Minimal attack surface with Alpine-based images

## 🏗️ Development Guidelines

### Adding New Services
1. Create new service project in `src/Services/`
2. Reference `SharedInfrastructure` project
3. Use `AddSharedInfrastructure()` in Program.cs
4. Add Dockerfile following the existing pattern
5. Update docker-compose.yml
6. Add Ocelot routing configuration

### Database Migrations
```bash
# Add migration
dotnet ef migrations add MigrationName --project src/Services/ServiceName

# Update database
dotnet ef database update --project src/Services/ServiceName
```

### Testing
```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## 🚀 Production Deployment

### Using Production Docker Compose
1. **Set environment variables**
   ```bash
   export JWT_SECRET_KEY="your-super-secret-key-here"
   export JWT_ISSUER="your-issuer"
   export JWT_AUDIENCE="your-audience"
   export IDENTITY_DB_CONNECTION_STRING="your-connection-string"
   export CATALOG_DB_CONNECTION_STRING="your-connection-string"
   ```

2. **Deploy with production configuration**
   ```bash
   docker-compose -f docker-compose.prod.yml up -d
   ```

### Kubernetes Deployment
Kubernetes manifests are available in the `k8s/` directory (coming soon).

## 📋 API Documentation

### Authentication Endpoints
- `POST /api/auth/login` - User authentication

### Catalog Endpoints
- `GET /api/products` - Get all products (anonymous)
- `GET /api/products/{id}` - Get product by ID (anonymous)
- `POST /api/products` - Create product (authenticated)
- `PUT /api/products/{id}` - Update product (authenticated)
- `DELETE /api/products/{id}` - Delete product (authenticated)

### Cart Endpoints
- `GET /api/cart` - Get user's cart (authenticated)
- `POST /api/cart/items` - Add item to cart (authenticated)
- `PUT /api/cart/items/{productId}` - Update cart item quantity (authenticated)
- `DELETE /api/cart/items/{productId}` - Remove item from cart (authenticated)
- `DELETE /api/cart` - Clear entire cart (authenticated)

### Gateway Routes
All API calls should go through the API Gateway at `http://localhost:5000`:
- `/api/auth/*` → Identity Service
- `/api/products/*` → Catalog Service
- `/api/cart/*` → Cart Service

## 🛠️ Built With

- **.NET 8** - Runtime and framework
- **ASP.NET Core** - Web API framework
- **Entity Framework Core** - ORM
- **Ocelot** - API Gateway
- **Serilog** - Structured logging
- **FluentValidation** - Input validation
- **Polly** - Resilience patterns
- **Docker** - Containerization
- **SQL Server** - Database
- **Redis** - Caching
- **RabbitMQ** - Message broker
- **Elasticsearch** - Search and logging
- **Prometheus** - Metrics
- **Grafana** - Monitoring dashboards

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Ensure all tests pass
6. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Troubleshooting

### Common Issues

1. **Port conflicts**
   - Ensure ports 5000-5002, 1433, 6379, 5672, 9200, 5601, 9090, 3000 are available

2. **Database connection issues**
   - Wait for SQL Server container to be fully ready (check health status)
   - Verify connection strings in configuration

3. **JWT authentication failures**
   - Ensure all services use the same JWT secret key
   - Check token expiration settings

4. **Service discovery issues**
   - Verify all services are on the same Docker network
   - Check service names in Ocelot configuration

### Getting Help
- Check the logs: `docker-compose logs [service-name]`
- View health status: `curl http://localhost:[port]/health`
- Monitor metrics: Access Grafana at http://localhost:3000
