PROFILE=${1:-dev}
# Define which compose files to use based on the profile
#docker-compose down

if [ "$PROFILE" == "dev" ]; then
    echo "Shutting docker compose"
    docker-compose -f engine.compose.yml down -v
elif [ "$PROFILE" == "config" ]; then
    echo "Shutting Down Config Server"
    docker-compose -f config.compose.yml down -v
elif [ "$PROFILE" == "kafka" ]; then
    echo "Shutting Down Kafka and Zookeeper"
    docker-compose -f kafka.compose.yml down -v

else
    echo "Unknown profile: $PROFILE"
    exit 1
fi
