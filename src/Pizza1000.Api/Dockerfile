FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo
COPY src/ src/
RUN dotnet publish src/Pizza1000.Api -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN mkdir -p /dados && chown app /dados
VOLUME /dados
USER app
ENTRYPOINT ["dotnet", "Pizza1000.Api.dll"]
