FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8030
EXPOSE 8030

COPY out/ .

ENTRYPOINT ["dotnet", "large-electronics-service.dll"]