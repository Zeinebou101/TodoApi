## Zeinebou El Wely CHEIKH ABD EDAIM

# TodoApi — ASP.NET Core Web API avec MongoDB

API REST sécurisée avec JWT et rôles, construite avec ASP.NET Core et MongoDB.

## Stack technique
- ASP.NET Core 10
- MongoDB
- JWT Authentication
- ASP.NET Core Identity
- Docker

## Prérequis
- Docker Desktop installé et en cours d'exécution

## Lancer l'application avec Docker
```bash
docker compose up --build
```

L'API sera disponible sur : http://localhost:8080/swagger

## Endpoints

### Authentification (public)
| Méthode | Endpoint | Description |
|---------|----------|-------------|
| POST | /api/auth/register | Créer un compte |
| POST | /api/auth/login | Se connecter |

### Books (authentification requise)
| Méthode | Endpoint | Rôle requis |
|---------|----------|-------------|
| GET | /api/books | user, admin |
| GET | /api/books/{id} | user, admin |
| POST | /api/books | admin uniquement |
| PUT | /api/books/{id} | admin uniquement |
| DELETE | /api/books/{id} | admin uniquement |

## Compte admin par défaut
- Email : admin@todoapi.com
- Mot de passe : Admin123!

## Tester avec Swagger
1. Ouvrir http://localhost:8080/swagger
2. POST /api/auth/login avec les identifiants admin
3. Copier le token reçu
4. Cliquer sur Authorize et entrer : `Bearer {token}`
5. Tester les endpoints