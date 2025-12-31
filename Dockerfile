FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["HajjSystemApi/HajjSystemApi.csproj", "HajjSystemApi/"]
RUN dotnet restore "HajjSystemApi/HajjSystemApi.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/HajjSystemApi"
RUN dotnet build "HajjSystemApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "HajjSystemApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HajjSystemApi.dll"]
