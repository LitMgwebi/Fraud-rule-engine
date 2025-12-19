FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8010
EXPOSE 8010

COPY out/ .

ENTRYPOINT ["dotnet", "high-value-service.dll"]