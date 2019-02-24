dotnet ef migrations remove --project DAL --startup-project WebApp
dotnet ef migrations add InitialDbCreation --project DAL --startup-project WebApp
