read -p "Environment: " environment
read -p "Migration: " migration

dotnet ef migrations add $migration --output-dir .\\Context\\Migrations -- --environment $environment