PROFILE=${1:-engine}
# Define which compose files to use based on the profile
#docker-compose down
#!/bin/bash
set -e

if [ "$PROFILE" == "engine" ]; then
    echo "Running Development Profile"
    docker-compose -f engine.compose.yml up --build
elif [ "$PROFILE" == "config" ]; then
    echo "Running Config Server"
    docker-compose -f config.compose.yml -p config up --build
elif [ "$PROFILE" == "kafka" ]; then
    echo "Running Kafka and Zookeeper"
    docker-compose -f kafka.compose.yml -p kafka up --build
elif [ "$PROFILE" == "all" ]; then
    echo "Running All Services"
     docker-compose \
          -f config.compose.yml \
          -f kafka.compose.yml \
          -f engine.compose.yml \
          up --build \
          fraud-flow-proxy \
          high-value-service \
          large-electronics-service
else
    echo "Unknown profile: $PROFILE"
    exit 1
fi
