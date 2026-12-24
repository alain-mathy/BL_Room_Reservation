## Guide : Créer et maintenir un Template Multi-Projets (.NET / Visual Studio)

Ce guide explique comment transformer une solution .NET existante (par exemple Server + Client + Shared) en un modèle réutilisable directement depuis la fenêtre "Créer un projet" de Visual Studio.

## Préparer la solution source

1. Copier le projet de référence dans un dossier dédié aux templates (ex. D:\csharp\Templates\MonTemplate\).
2. Ne garder qu'une seule solution à la racine du dossier (un seul fichier .slnx ou .sln).
3. Vérifier l'arborescence à la racine du dossier template :
    ```text
    MonTemplate/
    ├── .template.config/
    │   └── template.json
    ├── NomSource.slnx              (ou .sln)
    ├── NomSource/                  (Projet Server)
    ├── NomSource.Client/           (Projet Client)
    └── NomSource.Shared/           (Projet Shared)
    ```

4. Nettoyer les fichiers temporaires et sensibles

## Avant d'installer le template, supprimer impérativement :

• Dossiers de build et IDE : bin/, obj/, .vs/, .git/ (dans la racine et dans chaque sous-projet).

• Migrations EF Core : le dossier Migrations/ (pour repartir d'une base vierge sur chaque futur projet).

• Secrets et mots de passe : vider les clés API, mots de passe SMTP ou chaînes de connexion sensibles dans appsettings.json et appsettings.Development.json.

## Configurer .template.config/template.json

1. Créer un dossier nommé exactement .template.config à la racine du template (au même niveau que le fichier .slnx / .sln).
2. Créer un fichier template.json à l'intérieur :
    ```json
    {
        "$schema": "http://schemastore.org",
        "author": "Alain Mathy",
        "classifications": [
            "Web",
            "Blazor",
            "InteractiveAuto"
        ],
        "identity": "Custom.BlazorAuto.Starter",
        "name": "Blazor Auto Starter (Shared + Toast + Address + Auth + User)",
        "shortName": "bl_crud_user",
        "description": "Solution Blazor InteractiveAuto avec Server, Client, Shared, ToastService, AddressAutocomplete, Auth et User.",
        "sourceName": "BL_Crud_User_Template",
        "preferNameDirectory": true,
        "tags": {
            "language": "C#",
            "type": "solution"
        },
        "sources": [
            {
            "modifiers": [
                {
                "exclude": [
                    ".template.config/**/*",
                    ".git/**/*",
                    ".vs/**/*",
                    "**/bin/**/*",
                    "**/obj/**/*",
                    "**/Migrations/**/*",
                    "**/migrations/**/*",
                    "update-template.ps1",
                    "README.md"
                ]
                }
            ]
            }
        ]
    }
    ```

3. Points clés à vérifier dans template.json

    • sourceName : doit correspondre exactement au nom des dossiers, .csproj, .slnx et namespaces actuels de votre template. Lors de la création d'un nouveau projet, toutes les occurrences de NomSource (dossiers, fichiers, namespaces, cookies, chaînes) seront remplacées par le nom choisi.

    • identity : doit être unique pour chaque template différent que vous créez.

    • shortName : nom court utilisable en ligne de commande (dotnet new bl_crud_user -n NouveauProjet).

4. Script PowerShell de nettoyage & mise à jour automatique

    Créez un fichier update-template.ps1 à la racine de D:\csharp\Templates\MonTemplate\ avec le contenu suivant :
    ```powershell
    $templatePath = $PSScriptRoot

    Write-Host "1. Nettoyage des dossiers bin, obj et .vs..." -ForegroundColor Cyan
    Get-ChildItem -Path $templatePath -Include bin, obj, .vs -Recurse -Force -Directory | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue

    Write-Host "2. Installation / Mise a jour du template .NET..." -ForegroundColor Cyan
    dotnet new install $templatePath --force

    Write-Host "Termine ! Le template est pret dans Visual Studio." -ForegroundColor Green
    Pause
    ```
    
    ```text
    Utilisation : 
    À chaque fois que vous modifiez un fichier dans votre template, faites simplement un clic droit sur update-template.ps1 → Exécuter avec PowerShell. Il nettoiera tous les résidus de compilation et mettra à jour le modèle automatiquement.
    ```

## Commandes utiles (Installation, Mise à jour, Suppression)

Ouvrir un terminal (PowerShell ou Invite de commandes) :

Installer le template. Attention, MonTemplate doit être remplacé par par la valaur de "sourceName" et "Votre Nom" par la valeur de "author" dans Template.json

```bash
dotnet new install D:\csharp\Templates\MonTemplate
```
Mettre à jour le template après une modification

```bash
dotnet new install D:\csharp\Templates\MonTemplate --force
```

Lister les templates personnalisés installés

```bash
dotnet new list --author "Votre Nom"
```

Désinstaller le template

```bash
dotnet new uninstall D:\csharp\Templates\MonTemplate
```

## Utiliser le template dans Visual Studio

1. Ouvrir Visual Studio → Créer un projet (Create a new project).
2. Rechercher le name défini dans template.json (ex. Blazor Auto Starter).
3. Si le template n'apparaît pas :
	• Aller dans Outils → Options → Environnement → Fonctionnalités d'aperçu.
	• Cocher "Afficher tous les modèles .NET Core dans la boîte de dialogue Nouveau projet".
	• Redémarrer Visual Studio.
4. Saisir le nom du nouveau projet, valider et lancer une compilation (Ctrl + Shift + B).


## Après la création d'un projet (Checklist de démarrage)

Une fois votre nouveau projet généré (ex. MonNouveauProjet), suivez ces étapes pour le lancer :
1. Configurer la chaîne de connexion :
	• Ouvrir MonNouveauProjet/appsettings.json (ou appsettings.Development.json) et adapter ConnectionStrings:DefaultConnection avec le nom de la nouvelle base de données (si nécessaire).

2. Générer et appliquer la migration initiale EF Core :
	
    • Ouvrir un terminal à la racine de la solution (ou dans la console du Gestionnaire de package Visual Studio) :
    * **Via .NET CLI** :
        ```bash
        dotnet ef migrations add InitialCreate --project MonNouveauProjet
        dotnet ef database update --project MonNouveauProjet
        ```
   * **Ou via le Gestionnaire de package** :
        ```powershell
        Add-Migration InitialCreate
        Update-Database
        ```

3. Vérifier le nom du cookie d'authentification (optionnel) :
	• Dans Program.cs (projet Server), personnaliser options.Cookie.Name si plusieurs applications tournent simultanément sur localhost.
4. Lancer l'application (F5) et vérifier la connexion avec le compte Admin par défaut créé au démarrage (Seed).

## Compte initial par défaut

Role: Admin	

User: admin@admin.com

Password: Test1234

## Rôle par défaut
Admin, Manager, User
