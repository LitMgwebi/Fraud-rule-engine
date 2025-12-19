FROM eclipse-temurin:21-jre

WORKDIR /app

COPY target/fraud-engine-config-server-0.0.1-SNAPSHOT.jar app.jar

EXPOSE 8050

ENTRYPOINT ["java", "-jar", "app.jar"]