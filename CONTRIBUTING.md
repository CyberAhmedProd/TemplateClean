# Guide de Contribution

## Architecture du Projet

### Backend - Clean Architecture

Le backend suit les principes de Clean Architecture avec 4 couches :

#### 1. Ged.Domain (Couche Domaine)
- **Responsabilité** : Logique métier pure
- **Contenu** :
  - Entités métier (Document, User, Role, etc.)
  - Interfaces de repositories
  - Value Objects
  - Règles métier
- **Dépendances** : Aucune
- **Règles** :
  - Pas de dépendances externes
  - Entités riches (pas anémiques)
  - Validation métier dans les entités

#### 2. Ged.Application (Couche Application)
- **Responsabilité** : Cas d'utilisation et orchestration
- **Contenu** :
  - DTOs (Data Transfer Objects)
  - Commands et Queries (CQRS)
  - Handlers MediatR
  - Validators FluentValidation
  - Mapping AutoMapper
- **Dépendances** : Ged.Domain uniquement
- **Règles** :
  - Pas de logique métier
  - Orchestration uniquement
  - Validation des entrées

#### 3. Ged.Infrastructure (Couche Infrastructure)
- **Responsabilité** : Implémentation technique
- **Contenu** :
  - DbContext Entity Framework
  - Repositories
  - Configurations EF Core
  - Services externes
- **Dépendances** : Ged.Domain, Ged.Application
- **Règles** :
  - Implémentation des interfaces du Domain
  - Pas de logique métier

#### 4. Ged.API (Couche Présentation)
- **Responsabilité** : Point d'entrée HTTP
- **Contenu** :
  - Controllers REST
  - Middleware
  - Configuration
  - Swagger
- **Dépendances** : Toutes les couches
- **Règles** :
  - Controllers minimalistes
  - Délégation à MediatR
  - Gestion des erreurs

### Frontend - Angular

Structure modulaire avec Standalone Components :

```
src/app/
├── core/              # Services globaux, Interceptors, Guards
├── shared/            # Composants, Directives, Pipes réutilisables
└── features/          # Modules métier (documents, users, etc.)
    └── documents/
        ├── components/
        ├── services/
        └── models/
```

## Conventions de Code

### Backend (.NET)

#### Nommage
- **Classes** : PascalCase (ex: `DocumentService`)
- **Méthodes** : PascalCase (ex: `GetDocumentById`)
- **Variables** : camelCase (ex: `documentId`)
- **Constantes** : PascalCase (ex: `MaxFileSize`)
- **Interfaces** : I + PascalCase (ex: `IDocumentRepository`)

#### Entités
```csharp
public class Document : BaseEntity
{
    // Propriétés privées avec setters privés
    public string Title { get; private set; }
    
    // Constructeur privé pour EF Core
    private Document() { }
    
    // Constructeur public avec validation
    public Document(string title)
    {
        SetTitle(title);
    }
    
    // Méthodes métier
    public void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty");
        Title = title;
    }
}
```

#### Commands et Queries
```csharp
// Command
public record CreateDocumentCommand(
    string Title,
    string Description
) : IRequest<DocumentDto>;

// Query
public record GetDocumentByIdQuery(int Id) : IRequest<DocumentDto?>;
```

#### Validators
```csharp
public class CreateDocumentCommandValidator : AbstractValidator<CreateDocumentCommand>
{
    public CreateDocumentCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200);
    }
}
```

### Frontend (Angular)

#### Nommage
- **Components** : kebab-case (ex: `document-list.component.ts`)
- **Services** : kebab-case (ex: `document.service.ts`)
- **Classes** : PascalCase (ex: `DocumentService`)
- **Variables** : camelCase (ex: `documentList`)
- **Constantes** : UPPER_SNAKE_CASE (ex: `API_URL`)

#### Services
```typescript
@Injectable({
  providedIn: 'root'
})
export class DocumentService {
  private apiUrl = `${environment.apiUrl}/documents`;

  constructor(private http: HttpClient) {}

  getDocuments(): Observable<Document[]> {
    return this.http.get<Document[]>(this.apiUrl);
  }
}
```

#### Components
```typescript
@Component({
  selector: 'app-document-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './document-list.component.html',
  styleUrls: ['./document-list.component.scss']
})
export class DocumentListComponent implements OnInit {
  documents: Document[] = [];

  constructor(private documentService: DocumentService) {}

  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.documentService.getDocuments().subscribe({
      next: (docs) => this.documents = docs,
      error: (err) => console.error(err)
    });
  }
}
```

## Workflow de Développement

### 1. Créer une nouvelle fonctionnalité

#### Backend

1. **Domain** : Créer/modifier les entités
```bash
backend/Ged.Domain/Entities/NewEntity.cs
```

2. **Application** : Créer DTOs, Commands, Queries
```bash
backend/Ged.Application/DTOs/NewEntityDto.cs
backend/Ged.Application/Commands/CreateNewEntityCommand.cs
backend/Ged.Application/Queries/GetNewEntityQuery.cs
```

3. **Infrastructure** : Implémenter repositories
```bash
backend/Ged.Infrastructure/Repositories/NewEntityRepository.cs
backend/Ged.Infrastructure/Configurations/NewEntityConfiguration.cs
```

4. **API** : Créer controller
```bash
backend/Ged.API/Controllers/NewEntitiesController.cs
```

5. **Migration**
```bash
dotnet ef migrations add AddNewEntity --project Ged.Infrastructure --startup-project Ged.API
dotnet ef database update --project Ged.Infrastructure --startup-project Ged.API
```

#### Frontend

1. **Model** : Créer interface
```bash
frontend/src/app/features/new-entity/models/new-entity.model.ts
```

2. **Service** : Créer service
```bash
frontend/src/app/features/new-entity/services/new-entity.service.ts
```

3. **Component** : Créer composant
```bash
ng generate component features/new-entity/components/new-entity-list --standalone
```

### 2. Tests

#### Backend
```bash
# Créer un projet de tests
dotnet new xunit -n Ged.Tests

# Ajouter les références
dotnet add Ged.Tests reference Ged.Domain
dotnet add Ged.Tests reference Ged.Application
```

#### Frontend
```bash
# Lancer les tests
npm test

# Tests avec couverture
npm run test:coverage
```

### 3. Git Workflow

```bash
# Créer une branche
git checkout -b feature/nouvelle-fonctionnalite

# Commits
git add .
git commit -m "feat: ajout de la fonctionnalité X"

# Push
git push origin feature/nouvelle-fonctionnalite

# Pull Request
# Créer une PR sur GitHub/GitLab
```

## Bonnes Pratiques

### Backend

1. **Async/Await** : Toujours utiliser async/await
2. **CancellationToken** : Passer dans toutes les méthodes async
3. **Validation** : Valider dans Application avec FluentValidation
4. **Exceptions** : Utiliser des exceptions métier personnalisées
5. **Logging** : Logger les erreurs et informations importantes
6. **DTOs** : Ne jamais exposer les entités directement

### Frontend

1. **Observables** : Toujours unsubscribe ou utiliser async pipe
2. **Services** : Logique métier dans les services
3. **Components** : Components minimalistes
4. **Types** : Toujours typer (pas de `any`)
5. **Reactive Forms** : Utiliser pour les formulaires complexes
6. **Lazy Loading** : Charger les modules à la demande

## Checklist avant PR

- [ ] Code compile sans erreurs
- [ ] Tests passent
- [ ] Pas de warnings
- [ ] Code formaté
- [ ] Documentation à jour
- [ ] Migration créée (si nécessaire)
- [ ] Swagger à jour
- [ ] README mis à jour (si nécessaire)

## Questions ?

Ouvrir une issue sur GitHub pour toute question.
