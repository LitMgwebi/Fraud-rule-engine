FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app
EXPOSE 8010

COPY high-value-service/publish/ .
ENTRYPOINT ["dotnet", "high-value-service.dll"]