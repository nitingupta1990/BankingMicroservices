FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["src/Services/CustomerService/CustomerService.API/CustomerService.API.csproj", "src/Services/CustomerService/CustomerService.API/"]
COPY ["Shared/Banking.Shared/Banking.Shared.csproj", "Shared/Banking.Shared/"]
RUN dotnet restore "src/Services/CustomerService/CustomerService.API/CustomerService.API.csproj"
COPY . .
RUN dotnet publish "src/Services/CustomerService/CustomerService.API/CustomerService.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "CustomerService.API.dll"]
