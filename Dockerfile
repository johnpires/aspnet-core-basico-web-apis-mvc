# Dockerfile para TarefasApi
# Build: docker build -t tarefas-api .
# Run:   docker run -p 8080:80 tarefas-api
# Acesse: http://localhost:8080

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TarefasApi/TarefasApi.csproj", "TarefasApi/"]
RUN dotnet restore "TarefasApi/TarefasApi.csproj"
COPY . .
WORKDIR "/src/TarefasApi"
RUN dotnet build "TarefasApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TarefasApi.csproj" -c Release -o /app/publish \
    /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TarefasApi.dll"]
