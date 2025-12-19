FROM eclipse-temurin:21-jre

LABEL authors="LithiMgwebi"

WORKDIR /app

COPY target/fraud-flow-proxy-0.0.1-SNAPSHOT.jar app.jar

EXPOSE 8020

ENTRYPOINT [ "java", "-jar", "app.jar"]