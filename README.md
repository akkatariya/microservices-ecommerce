# .NET Microservices Architecture

This solution includes three microservices built with ASP.NET Core:

- **CatalogService** – Product listing and management
- **IdentityService** – JWT-based authentication and refresh tokens
- **ApiGateway** – Ocelot-based routing and token validation

## Features
- Clean architecture with separation of concerns
- Dockerized services with `docker-compose`
- Swagger, FluentValidation, CORS configured
- CI/CD ready for GitHub Actions or Azure DevOps

## Getting Started
```bash
docker-compose up --build
