PROFILE=${1:-engine}
# Define which compose files to use based on the profile
#docker-compose down
#!/bin/bash
set -e

if [ "$PROFILE" == "infra" ]; then
    echo "Running Infrastructure Profile"
    echo "Starting Databases, and Message Brokers"
    docker-compose -f docker-compose.dev.yml --profile infra up --build
elif [ "$PROFILE" == "config" ]; then
    echo "Running Config Server"
    echo "Enabling Configuration Management"
    docker-compose -f docker-compose.dev.yml --profile config up --build
elif [ "$PROFILE" == "proxy" ]; then
    echo "Running Proxy"
    echo "Starting Application Services: Proxy"
    docker-compose -f docker-compose.dev.yml --profile proxy up --build
elif [ "$PROFILE" == "apps" ]; then
    echo "Running Apps"
    echo "Starting Application Services: Services"
    docker-compose -f docker-compose.dev.yml --profile apps up --build
else
    echo "Unknown profile: $PROFILE"
    exit 1
fi
