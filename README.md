# Gestion de Flotte de Véhicules

Application WinForms C# avec Entity Framework Core + SQLite (Code First).

## Fonctionnalités

- 🚗 **Véhicules** – CRUD complet (matricule, marque, modèle, kilométrage, prochaine révision)
- 👤 **Conducteurs** – CRUD complet (nom, prénom, email, téléphone, n° permis)
- 🗺️ **Trajets** – CRUD complet (véhicule, conducteur, date, départ, arrivée, km)
- ⛽ **Carburant** – CRUD complet (véhicule, date, litres, prix/L, km → coût total calculé)
- 🔧 **Entretien** – CRUD complet (véhicule, date, type, prix, km, notes)
- 🏢 **Directions** – CRUD complet (nom, responsable, email, téléphone, adresse)

## Technologies

- .NET 10 · Windows Forms
- Entity Framework Core 10 (Code First)
- SQLite (`fleet.db`)

## Lancer le projet

```
cd flotte
dotnet run
```