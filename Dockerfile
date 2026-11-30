FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish Service.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /saida-que-nao-existe .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Service.dll"]
