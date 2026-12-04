# ---------- Build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["global.json", "Directory.Build.props", "./"]
COPY ["src/SIGMO.Core.Domain/SIGMO.Core.Domain.csproj", "src/SIGMO.Core.Domain/"]
COPY ["src/SIGMO.Core.Application/SIGMO.Core.Application.csproj", "src/SIGMO.Core.Application/"]
COPY ["src/SIGMO.Infrastructure.Persistence/SIGMO.Infrastructure.Persistence.csproj", "src/SIGMO.Infrastructure.Persistence/"]
COPY ["src/SIGMO.Presentation.API/SIGMO.Presentation.API.csproj", "src/SIGMO.Presentation.API/"]

RUN dotnet restore "src/SIGMO.Presentation.API/SIGMO.Presentation.API.csproj"

COPY . .
WORKDIR "/src/src/SIGMO.Presentation.API"
RUN dotnet publish "SIGMO.Presentation.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ---------- Runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "SIGMO.Presentation.API.dll"]
