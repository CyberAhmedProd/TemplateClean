# Commandes Utiles - GED

## 🐳 Docker

### Démarrage
```bash
# Démarrer tous les services
docker-compose up -d

# Démarrer avec rebuild
docker-compose up -d --build

# Démarrer uniquement MySQL (dev local)
docker-compose -f docker-compose.dev.yml up -d
```

### Logs
```bash
# Tous les services
docker-compose logs -f

# Service spécifique
docker-compose logs -f backend
docker-compose logs -f frontend
docker-compose logs -f mysql

# Dernières 100 lignes
docker-compose logs --tail=100 backend
```

### Gestion
```bash
# Voir le statut
docker-compose ps

# Redémarrer un service
docker-compose restart backend

# Arrêter tous les services
docker-compose down

# Arrêter et supprimer les volumes
docker-compose down -v

# Arrêter et supprimer tout (images incluses)
docker-compose down -v --rmi all
```

### Accès aux containers
```bash
# Shell dans le container backend
docker-compose exec backend bash

# Shell dans MySQL
docker-compose exec mysql mysql -uroot -proot

# Shell dans le container frontend
docker-compose exec frontend sh
```

## 🔧 Backend (.NET)

### Build & Run
```bash
# Restaurer les packages
dotnet restore

# Build
dotnet build

# Build Release
dotnet build --configuration Release

# Run
dotnet run --project backend/Ged.API

# Watch (auto-reload)
dotnet watch --project backend/Ged.API
```

### Entity Framework
```bash
# Créer une migration
dotnet ef migrations add MigrationName \
  --project backend/Ged.Infrastructure \
  --startup-project backend/Ged.API

# Appliquer les migrations
dotnet ef database update \
  --project backend/Ged.Infrastructure \
  --startup-project backend/Ged.API

# Supprimer la dernière migration
dotnet ef migrations remove \
  --project backend/Ged.Infrastructure \
  --startup-project backend/Ged.API

# Lister les migrations
dotnet ef migrations list \
  --project backend/Ged.Infrastructure \
  --startup-project backend/Ged.API

# Générer un script SQL
dotnet ef migrations script \
  --project backend/Ged.Infrastructure \
  --startup-project backend/Ged.API \
  --output migration.sql

# Revenir à une migration spécifique
dotnet ef database update MigrationName \
  --project backend/Ged.Infrastructure \
  --startup-project backend/Ged.API

# Supprimer la base de données
dotnet ef database drop \
  --project backend/Ged.Infrastructure \
  --startup-project backend/Ged.API
```

### Tests
```bash
# Créer un projet de tests
dotnet new xunit -n Ged.Tests

# Ajouter au solution
dotnet sln add Ged.Tests/Ged.Tests.csproj

# Lancer les tests
dotnet test

# Avec couverture
dotnet test /p:CollectCoverage=true
```

### Packages
```bash
# Ajouter un package
dotnet add backend/Ged.API/Ged.API.csproj package PackageName

# Supprimer un package
dotnet remove backend/Ged.API/Ged.API.csproj package PackageName

# Lister les packages
dotnet list backend/Ged.API/Ged.API.csproj package

# Mettre à jour les packages
dotnet restore --force
```

## 🅰️ Frontend (Angular)

### Installation & Build
```bash
cd frontend

# Installer les dépendances
npm install

# Démarrer en mode dev
npm start
# ou
ng serve

# Build de production
npm run build
# ou
ng build --configuration production

# Build avec watch
ng build --watch
```

### Génération de code
```bash
# Générer un component
ng generate component features/documents/components/document-form --standalone

# Générer un service
ng generate service features/documents/services/document

# Générer un guard
ng generate guard core/guards/auth

# Générer un interceptor
ng generate interceptor core/interceptors/error

# Générer un pipe
ng generate pipe shared/pipes/file-size
```

### Tests
```bash
# Tests unitaires
npm test
# ou
ng test

# Tests avec couverture
ng test --code-coverage

# Tests E2E
ng e2e
```

### Linting & Formatting
```bash
# Linter
ng lint

# Fix automatique
ng lint --fix
```

## 🗄️ MySQL

### Connexion
```bash
# Via Docker
docker-compose exec mysql mysql -uroot -proot

# Via client local
mysql -h localhost -P 3306 -u root -p
```

### Commandes SQL
```sql
-- Voir les bases de données
SHOW DATABASES;

-- Utiliser la base GED
USE ged;

-- Voir les tables
SHOW TABLES;

-- Voir la structure d'une table
DESCRIBE Documents;

-- Voir les données
SELECT * FROM Users;
SELECT * FROM Documents;
SELECT * FROM Roles;

-- Compter les enregistrements
SELECT COUNT(*) FROM Documents;

-- Supprimer toutes les données
TRUNCATE TABLE Documents;

-- Supprimer la base
DROP DATABASE ged;

-- Créer la base
CREATE DATABASE ged;
```

### Backup & Restore
```bash
# Backup
docker-compose exec mysql mysqldump -uroot -proot ged > backup.sql

# Restore
docker-compose exec -T mysql mysql -uroot -proot ged < backup.sql
```

## 🔍 Debugging

### Backend
```bash
# Voir les logs en temps réel
dotnet run --project backend/Ged.API | grep ERROR

# Avec verbosité
dotnet run --project backend/Ged.API --verbosity detailed
```

### Frontend
```bash
# Mode debug
ng serve --source-map

# Avec proxy API
ng serve --proxy-config proxy.conf.json
```

### Docker
```bash
# Inspecter un container
docker inspect ged-backend

# Voir les ressources utilisées
docker stats

# Voir les networks
docker network ls
docker network inspect ged-network
```

## 🧪 Tests API

### cURL
```bash
# Login
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Admin123!"}'

# Récupérer les documents (avec token)
curl -X GET http://localhost:8080/api/documents \
  -H "Authorization: Bearer YOUR_TOKEN"

# Créer un document
curl -X POST http://localhost:8080/api/documents \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -d '{
    "title": "Test Document",
    "description": "Description",
    "fileName": "test.pdf",
    "filePath": "/uploads/test.pdf",
    "fileSize": 1024,
    "mimeType": "application/pdf",
    "documentTypeId": 1,
    "folderId": 1,
    "uploadedByUserId": 1
  }'
```

### HTTPie (alternative à cURL)
```bash
# Installation
sudo apt install httpie

# Login
http POST http://localhost:8080/api/auth/login \
  username=admin password=Admin123!

# GET avec token
http GET http://localhost:8080/api/documents \
  Authorization:"Bearer YOUR_TOKEN"
```

## 📦 Nettoyage

### Backend
```bash
# Nettoyer les builds
dotnet clean

# Supprimer bin et obj
find . -name "bin" -o -name "obj" | xargs rm -rf
```

### Frontend
```bash
# Nettoyer node_modules
rm -rf frontend/node_modules

# Nettoyer le cache npm
npm cache clean --force

# Réinstaller
npm install
```

### Docker
```bash
# Supprimer les containers arrêtés
docker container prune

# Supprimer les images non utilisées
docker image prune

# Supprimer les volumes non utilisés
docker volume prune

# Tout nettoyer
docker system prune -a --volumes
```

## 🚀 Déploiement

### Build Production
```bash
# Backend
dotnet publish backend/Ged.API/Ged.API.csproj \
  -c Release \
  -o ./publish

# Frontend
cd frontend
npm run build
```

### Docker Production
```bash
# Build les images
docker-compose build

# Tag les images
docker tag ged-backend:latest myregistry/ged-backend:1.0.0
docker tag ged-frontend:latest myregistry/ged-frontend:1.0.0

# Push vers registry
docker push myregistry/ged-backend:1.0.0
docker push myregistry/ged-frontend:1.0.0
```

## 📊 Monitoring

### Logs
```bash
# Suivre les logs en temps réel
tail -f backend/Ged.API/logs/log.txt

# Chercher des erreurs
grep -i error backend/Ged.API/logs/log.txt
```

### Performance
```bash
# Voir l'utilisation des ressources
docker stats

# Voir les processus
docker-compose top
```

## 🔐 Sécurité

### Générer une nouvelle clé JWT
```bash
# Générer une clé aléatoire
openssl rand -base64 32
```

### Changer le mot de passe admin
```sql
-- Se connecter à MySQL
USE ged;

-- Générer un nouveau hash (utiliser BCrypt en ligne ou en C#)
UPDATE Users 
SET PasswordHash = '$2a$11$...' 
WHERE Username = 'admin';
```

## 💡 Astuces

### Alias utiles
```bash
# Ajouter dans ~/.bashrc ou ~/.zshrc
alias ged-start='docker-compose up -d'
alias ged-stop='docker-compose down'
alias ged-logs='docker-compose logs -f'
alias ged-build='dotnet build GedSolution.sln'
alias ged-test='dotnet test'
```

### Watch files
```bash
# Backend avec auto-reload
dotnet watch --project backend/Ged.API run

# Frontend avec auto-reload
cd frontend && npm start
```
