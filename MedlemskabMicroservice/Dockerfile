FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /FitLife

COPY . .
RUN dotnet restore
RUN dotnet publish -o /app/published-app

FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS runtime
WORKDIR /app
COPY --from=build /app/published-app /app

ENV ASPNETCORE_ENVIRONMENT=Development
EXPOSE 8080

ENTRYPOINT ["dotnet", "/app/MedlemskabMicroservice.dll"]