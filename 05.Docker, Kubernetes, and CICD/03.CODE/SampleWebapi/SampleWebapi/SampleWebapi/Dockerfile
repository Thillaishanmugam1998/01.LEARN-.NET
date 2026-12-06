# Stage 1: Build and Publish Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["SampleWebapi/SampleWebapi.csproj", "SampleWebapi/"]
COPY ["BAL/BAL.csproj", "BAL/"]
COPY ["DAL/DAL.csproj", "DAL/"]
RUN dotnet restore "SampleWebapi/SampleWebapi.csproj"
COPY . .
WORKDIR "/src/SampleWebapi"
RUN dotnet build "SampleWebapi.csproj" -c Release -o /app/build
RUN dotnet publish "SampleWebapi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime (Final) Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SampleWebapi.dll"]

