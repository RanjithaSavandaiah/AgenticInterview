# Multi-stage Dockerfile: Angular frontend + .NET backend in a single container
# Zero-cost deployment target: Render.com free tier

# ===== Stage 1: Build Angular Frontend =====
FROM node:22-alpine AS frontend-build
WORKDIR /app/ui
COPY src/AgenticInterview.UI/package*.json ./
RUN npm ci --no-audit --no-fund
COPY src/AgenticInterview.UI/ ./
RUN npx ng build --configuration production

# ===== Stage 2: Build .NET Backend =====
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build
WORKDIR /src
COPY src/AgenticInterview.Domain/ AgenticInterview.Domain/
COPY src/AgenticInterview.Application/ AgenticInterview.Application/
COPY src/AgenticInterview.Infrastructure/ AgenticInterview.Infrastructure/
COPY src/AgenticInterview.AgenticSystem/ AgenticInterview.AgenticSystem/
COPY src/AgenticInterview.Api/ AgenticInterview.Api/
RUN dotnet restore AgenticInterview.Api/AgenticInterview.Api.csproj
RUN dotnet publish AgenticInterview.Api/AgenticInterview.Api.csproj -c Release -o /app/publish --no-restore

# ===== Stage 3: Runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

# Copy .NET published output
COPY --from=backend-build /app/publish .

# Copy Angular build output into wwwroot (served by .NET static files middleware)
COPY --from=frontend-build /app/ui/dist/agentic-interview.ui/browser/ ./wwwroot/

# Render.com and Linux container configuration
ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=8080
# Prevent inotify limit (128) exhaustion error on shared Linux container hosts
ENV DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE=false
ENV DOTNET_USE_POLLING_FILE_WATCHER=true
EXPOSE 8080

ENTRYPOINT ["dotnet", "AgenticInterview.Api.dll"]
