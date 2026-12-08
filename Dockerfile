# Multi-stage Dockerfile for .NET 8 ASP.NET Core MVC
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["LearnLift/LearnLift.csproj", "LearnLift/"]
RUN dotnet restore "LearnLift/LearnLift.csproj"

COPY LearnLift/ LearnLift/
WORKDIR "/src/LearnLift"
RUN dotnet publish "LearnLift.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV Logging__RequestLogDirectory=/app/logs

RUN mkdir -p /app/logs

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LearnLift.dll"]
