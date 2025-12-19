FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
EXPOSE 8030

COPY large-electronics-service/publish/ .
ENTRYPOINT ["dotnet", "large-electronics-service.dll"]