FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["66bit_assignment.sln", "./"]
COPY ["66bit_assignment/66bit_assignment.csproj", "66bit_assignment/"]
COPY ["66bit_assignment.Tests/66bit_assignment.Tests.csproj", "66bit_assignment.Tests/"]

RUN dotnet restore "66bit_assignment/66bit_assignment.csproj"

COPY . .

WORKDIR "/src/66bit_assignment"
RUN dotnet publish "66bit_assignment.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "66bit_assignment.dll"]