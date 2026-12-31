# ----- Angular -----
FROM node:24-alpine AS ui
WORKDIR /ui
COPY src/AgenticInterview.UI/package*.json ./
RUN npm ci --no-audit --no-fund
COPY src/AgenticInterview.UI/ ./
RUN npm run build

# ----- .NET -----
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS api
WORKDIR /repo
COPY .editorconfig global.json Directory.Build.props Directory.Packages.props ./
COPY src/AgenticInterview.Domain/*.csproj src/AgenticInterview.Domain/
COPY src/AgenticInterview.Application/*.csproj src/AgenticInterview.Application/
COPY src/AgenticInterview.AgenticSystem/*.csproj src/AgenticInterview.AgenticSystem/
COPY src/AgenticInterview.Infrastructure/*.csproj src/AgenticInterview.Infrastructure/
COPY src/AgenticInterview.Api/*.csproj src/AgenticInterview.Api/
RUN dotnet restore src/AgenticInterview.Api
COPY src/ src/
RUN dotnet publish src/AgenticInterview.Api -c Release -o /publish --no-restore

# ----- Runtime -----
# Not Alpine: sqlite-vec, which stores the resume embeddings, has no build for musl.
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=api /publish ./
COPY --from=ui /ui/dist/agentic-interview.ui/browser/ ./wwwroot/
RUN mkdir data && chown $APP_UID data

ENV PORT=8080 \
    DOTNET_hostBuilder__reloadConfigOnChange=false
EXPOSE 8080
# Only matters with SQLite. With PostgreSQL, everything worth keeping is in the database.
VOLUME /app/data
USER $APP_UID
ENTRYPOINT ["dotnet", "AgenticInterview.Api.dll"]
