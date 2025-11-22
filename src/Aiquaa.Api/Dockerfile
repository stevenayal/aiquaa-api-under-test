FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Aiquaa.Api/Aiquaa.Api.csproj", "src/Aiquaa.Api/"]
COPY ["src/Aiquaa.Application/Aiquaa.Application.csproj", "src/Aiquaa.Application/"]
COPY ["src/Aiquaa.Domain/Aiquaa.Domain.csproj", "src/Aiquaa.Domain/"]
COPY ["src/Aiquaa.Infrastructure/Aiquaa.Infrastructure.csproj", "src/Aiquaa.Infrastructure/"]
RUN dotnet restore "src/Aiquaa.Api/Aiquaa.Api.csproj"
COPY . .
WORKDIR "/src/src/Aiquaa.Api"
RUN dotnet build "Aiquaa.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Aiquaa.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
ENTRYPOINT ["dotnet", "Aiquaa.Api.dll"]
