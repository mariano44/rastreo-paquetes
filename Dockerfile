# 1. Compila React.
FROM node:24-alpine AS frontend
WORKDIR /src
COPY frontend/package*.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

# 2. Compila la API.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend
WORKDIR /src
COPY backend/Rastreo.Api/Rastreo.Api.csproj ./
RUN dotnet restore
COPY backend/Rastreo.Api/ ./
RUN dotnet publish -c Release -o /app --no-restore

# 3. Imagen final: la API también sirve las pantallas, en un solo sitio.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=backend /app ./
COPY --from=frontend /src/dist ./wwwroot
RUN rm -f appsettings.Development.json
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Rastreo.Api.dll"]
