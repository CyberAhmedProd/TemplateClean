# Version et Changelog

## Version 1.0.0 (2026-03-02)

### 🎉 Release Initiale

#### Backend
- ✅ Clean Architecture avec 4 couches (Domain, Application, Infrastructure, API)
- ✅ .NET 8/10 avec Entity Framework Core
- ✅ MySQL 8 comme base de données
- ✅ CQRS avec MediatR
- ✅ Repository Pattern + Unit of Work
- ✅ JWT Authentication
- ✅ AutoMapper pour le mapping
- ✅ FluentValidation pour la validation
- ✅ Serilog pour le logging
- ✅ Swagger UI pour la documentation API
- ✅ Exception Handling global
- ✅ CORS configuré

#### Frontend
- ✅ Angular 17+ avec Standalone Components
- ✅ HTTP Interceptor pour JWT
- ✅ Services par domaine
- ✅ Routing configuré
- ✅ Environnements (dev/prod)

#### DevOps
- ✅ Docker multi-stage builds
- ✅ Docker Compose orchestration
- ✅ MySQL avec healthcheck
- ✅ Volumes persistants
- ✅ Network isolation

#### Documentation
- ✅ README complet
- ✅ Guide de démarrage rapide
- ✅ Guide de contribution
- ✅ Commandes utiles
- ✅ Résumé du projet

### Entités Créées
- Document
- DocumentType
- Folder
- User
- Role

### Endpoints API
- `POST /api/auth/login` - Authentification
- `GET /api/documents` - Liste des documents
- `GET /api/documents/{id}` - Détail d'un document
- `POST /api/documents` - Créer un document

### Données Initiales
- 1 utilisateur admin (admin / Admin123!)
- 2 rôles (Admin, User)
- 4 types de documents (PDF, Word, Excel, Image)
- 1 dossier racine

## Technologies

### Backend
- .NET 8/10
- Entity Framework Core 10.0.3
- MySql.EntityFrameworkCore 10.0.1
- MediatR 14.0.0
- AutoMapper 16.0.0
- FluentValidation 12.1.1
- JWT Bearer 10.0.3
- Serilog 10.0.0
- Swashbuckle 10.1.4
- BCrypt.Net-Next 4.1.0

### Frontend
- Angular 17+
- TypeScript 5.x
- RxJS 7.x
- Node.js 20

### Infrastructure
- MySQL 8
- Docker
- Docker Compose
- Nginx (pour le frontend)

## Roadmap

### Version 1.1.0 (Planifiée)
- [ ] Upload de fichiers
- [ ] Update et Delete pour documents
- [ ] Pagination avancée
- [ ] Recherche et filtres
- [ ] Gestion complète des utilisateurs
- [ ] Gestion des dossiers

### Version 1.2.0 (Planifiée)
- [ ] Angular Material UI
- [ ] Dashboard
- [ ] Statistiques
- [ ] Notifications
- [ ] Historique des modifications

### Version 2.0.0 (Future)
- [ ] Tests unitaires et d'intégration
- [ ] CI/CD
- [ ] Kubernetes deployment
- [ ] Monitoring (Prometheus, Grafana)
- [ ] Versioning des documents
- [ ] Workflow d'approbation
- [ ] Signature électronique

## Notes de Version

### Compatibilité
- .NET 8 ou supérieur
- Node.js 18 ou supérieur
- MySQL 8 ou supérieur
- Docker 20 ou supérieur

### Limitations Connues
- Upload de fichiers non implémenté (prévu v1.1.0)
- Pas de tests automatisés (prévu v2.0.0)
- Pas de CI/CD (prévu v2.0.0)

### Breaking Changes
Aucun (première version)

## Support

- Documentation : Voir README.md
- Issues : Ouvrir une issue sur le repository
- Questions : Consulter CONTRIBUTING.md

## Licence

MIT License

Copyright (c) 2026 GED Project

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
