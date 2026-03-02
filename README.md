# GED - Gestion Électronique de Documents

Application de gestion électronique de documents avec .NET 8 et Angular 17+.

## Architecture

### Backend (.NET 8)
- **Clean Architecture** (Domain, Application, Infrastructure, API)
- **Entity Framework Core** avec MySQL
- **CQRS** avec MediatR
- **JWT Authentication**
- **AutoMapper** pour le mapping
- **FluentValidation** pour la validation
- **Serilog** pour le logging

### Frontend (Angular 17+)
- **Standalone Components**
- **Reactive Forms**
- **HTTP Interceptors** pour JWT
- **Services** par domaine
- **Lazy Loading**

## Structure du Projet

```
GedSolution/
├── backend/
│   ├── Ged.Domain/          # Entités, Interfaces
│   ├── Ged.Application/     # DTOs, Commands, Queries, Validators
│   ├── Ged.Infrastructure/  # DbContext, Repositories
│   ├── Ged.API/            # Controllers, Middleware
│   └── Dockerfile
├── frontend/
│   ├── src/app/
│   │   ├── core/           # Services, Interceptors, Guards
│   │   ├── shared/         # Composants réutilisables
│   │   └── features/       # Modules métier
│   └── Dockerfile
└── docker-compose.yml
```

## Démarrage avec Docker

### Prérequis
- Docker
- Docker Compose

### Lancement

```bash
# Démarrer tous les services
docker-compose up -d

# Voir les logs
docker-compose logs -f

# Arrêter les services
docker-compose down
```

### Services disponibles
- **Frontend**: http://localhost:4200
- **Backend API**: http://localhost:8080
- **Swagger**: http://localhost:8080/swagger
- **MySQL**: localhost:3306

## Développement Local

### Backend

```bash
cd backend

# Restaurer les packages
dotnet restore

# Créer la migration initiale
dotnet ef migrations add InitialCreate --project Ged.Infrastructure --startup-project Ged.API

# Appliquer les migrations
dotnet ef database update --project Ged.Infrastructure --startup-project Ged.API

# Lancer l'API
dotnet run --project Ged.API
```

### Frontend

```bash
cd frontend

# Installer les dépendances
npm install

# Lancer en mode développement
npm start

# Build de production
npm run build
```

## Configuration

### Backend - appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=ged;user=root;password=root"
  },
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyForJWTTokenGeneration123456",
    "Issuer": "GedAPI",
    "Audience": "GedClient",
    "ExpirationMinutes": 60
  }
}
```

### Frontend - environment.ts

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:8080/api'
};
```

## Fonctionnalités

- ✅ CRUD Documents
- ✅ Upload de fichiers
- ✅ Types de documents
- ✅ Dossiers hiérarchiques
- ✅ Gestion des utilisateurs
- ✅ Gestion des rôles
- ✅ Authentification JWT
- ✅ Pagination
- ✅ Filtrage
- ✅ Audit (CreatedAt, CreatedBy, UpdatedAt)

## API Endpoints

### Documents
- `GET /api/documents/{id}` - Récupérer un document
- `POST /api/documents` - Créer un document
- `PUT /api/documents/{id}` - Modifier un document
- `DELETE /api/documents/{id}` - Supprimer un document

### Authentication
- `POST /api/auth/login` - Connexion
- `POST /api/auth/register` - Inscription

## Technologies

### Backend
- .NET 8
- Entity Framework Core 10
- MySQL 8
- JWT Bearer Authentication
- MediatR
- AutoMapper
- FluentValidation
- Serilog

### Frontend
- Angular 17+
- TypeScript
- RxJS
- Standalone Components

### DevOps
- Docker
- Docker Compose
- Nginx

## Bonnes Pratiques Implémentées

- ✅ Clean Architecture
- ✅ SOLID Principles
- ✅ Repository Pattern
- ✅ Unit of Work
- ✅ CQRS
- ✅ DTO Separation
- ✅ Validation côté API
- ✅ Exception Handling Global
- ✅ Logging Structuré
- ✅ Async/Await
- ✅ Configuration via appsettings

## Licence

MIT
