FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["src/Services/AccountService/AccountService.API/AccountService.API.csproj", "src/Services/AccountService/AccountService.API/"]
COPY ["Shared/Banking.Shared/Banking.Shared.csproj", "Shared/Banking.Shared/"]
RUN dotnet restore "src/Services/AccountService/AccountService.API/AccountService.API.csproj"
COPY . .
RUN dotnet publish "src/Services/AccountService/AccountService.API/AccountService.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "AccountService.API.dll"]
