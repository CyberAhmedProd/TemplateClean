# Guide de Démarrage Rapide - GED

## Prérequis

- Docker et Docker Compose installés
- Ports disponibles : 3306 (MySQL), 8080 (Backend), 4200 (Frontend)

## Démarrage Rapide avec Docker

### Option 1 : Script automatique (Linux/Mac)

```bash
./start.sh
```

### Option 2 : Commandes manuelles

```bash
# Démarrer tous les services
docker-compose up -d

# Voir les logs
docker-compose logs -f

# Arrêter les services
docker-compose down
```

## Accès à l'Application

Une fois les services démarrés :

- **Frontend Angular** : http://localhost:4200
- **Backend API** : http://localhost:8080
- **Swagger UI** : http://localhost:8080/swagger
- **MySQL** : localhost:3306

## Identifiants par Défaut

```
Username: admin
Password: Admin123!
```

## Développement Local (Sans Docker)

### Backend

```bash
cd backend

# Installer les dépendances
dotnet restore

# Créer la base de données
dotnet ef migrations add InitialCreate --project Ged.Infrastructure --startup-project Ged.API
dotnet ef database update --project Ged.Infrastructure --startup-project Ged.API

# Lancer l'API
dotnet run --project Ged.API
```

L'API sera disponible sur : http://localhost:5000

### Frontend

```bash
cd frontend

# Installer les dépendances
npm install

# Lancer en mode développement
npm start
```

Le frontend sera disponible sur : http://localhost:4200

## Structure de la Base de Données

### Tables créées automatiquement :

- **Users** : Utilisateurs du système
- **Roles** : Rôles (Admin, User)
- **Documents** : Documents uploadés
- **DocumentTypes** : Types de documents (PDF, Word, Excel, Image)
- **Folders** : Dossiers hiérarchiques

### Données initiales :

- 1 utilisateur admin (admin / Admin123!)
- 2 rôles (Admin, User)
- 4 types de documents
- 1 dossier racine

## Tests de l'API

### Authentification

```bash
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Admin123!"}'
```

### Récupérer tous les documents

```bash
curl -X GET http://localhost:8080/api/documents \
  -H "Authorization: Bearer YOUR_TOKEN"
```

## Commandes Utiles

### Docker

```bash
# Voir les logs d'un service spécifique
docker-compose logs -f backend
docker-compose logs -f frontend
docker-compose logs -f mysql

# Redémarrer un service
docker-compose restart backend

# Reconstruire les images
docker-compose build --no-cache

# Supprimer tout (containers, volumes, images)
docker-compose down -v --rmi all
```

### Entity Framework

```bash
# Créer une nouvelle migration
dotnet ef migrations add MigrationName --project Ged.Infrastructure --startup-project Ged.API

# Appliquer les migrations
dotnet ef database update --project Ged.Infrastructure --startup-project Ged.API

# Supprimer la dernière migration
dotnet ef migrations remove --project Ged.Infrastructure --startup-project Ged.API

# Voir les migrations
dotnet ef migrations list --project Ged.Infrastructure --startup-project Ged.API
```

## Dépannage

### Le backend ne démarre pas

1. Vérifier que MySQL est bien démarré : `docker-compose ps`
2. Vérifier les logs : `docker-compose logs backend`
3. Vérifier la connexion à MySQL : `docker-compose exec mysql mysql -uroot -proot`

### Le frontend ne se connecte pas au backend

1. Vérifier que le backend est accessible : `curl http://localhost:8080/api/documents`
2. Vérifier la configuration CORS dans `backend/Ged.API/Program.cs`
3. Vérifier l'URL de l'API dans `frontend/src/environments/environment.ts`

### Erreur de migration de base de données

```bash
# Supprimer la base de données et recommencer
docker-compose down -v
docker-compose up -d
```

## Architecture

```
GedSolution/
├── backend/
│   ├── Ged.Domain/          # Entités métier, Interfaces
│   ├── Ged.Application/     # DTOs, CQRS, Validators
│   ├── Ged.Infrastructure/  # EF Core, Repositories
│   └── Ged.API/            # Controllers, Middleware
└── frontend/
    └── src/app/
        ├── core/           # Services globaux, Interceptors
        ├── shared/         # Composants réutilisables
        └── features/       # Modules métier
```

## Prochaines Étapes

1. Tester l'authentification via Swagger
2. Créer des types de documents
3. Créer des dossiers
4. Uploader des documents
5. Personnaliser les rôles et permissions

## Support

Pour toute question ou problème, consultez :
- README.md pour la documentation complète
- Swagger UI pour tester l'API
- Logs Docker pour le débogage
