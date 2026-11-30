FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY backend/GramSahayak.Domain/GramSahayak.Domain.csproj backend/GramSahayak.Domain/
COPY backend/GramSahayak.Application/GramSahayak.Application.csproj backend/GramSahayak.Application/
COPY backend/GramSahayak.Infrastructure/GramSahayak.Infrastructure.csproj backend/GramSahayak.Infrastructure/
COPY backend/GramSahayak.Api/GramSahayak.Api.csproj backend/GramSahayak.Api/
RUN dotnet restore backend/GramSahayak.Api/GramSahayak.Api.csproj
COPY backend/ backend/
RUN dotnet publish backend/GramSahayak.Api/GramSahayak.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "GramSahayak.Api.dll"]
