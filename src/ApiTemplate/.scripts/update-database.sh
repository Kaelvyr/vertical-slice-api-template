read -p "Environment: " environment
read -p "From: " from
read -p "To: " to

dotnet ef database update $from $to -- --environment $environment