FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["FileStoringService/FileStoring.Entities/FileStoring.Entities.csproj", "FileStoringService/FileStoring.Entities/"]
COPY ["FileStoringService/FileStoring.Infrastructure/FileStoring.Infrastructure.csproj", "FileStoringService/FileStoring.Infrastructure/"]
COPY ["FileStoringService/FileStoring.UseCases/FileStoring.UseCases.csproj", "FileStoringService/FileStoring.UseCases/"]
COPY ["FileStoringService/FileStoring.Web/FileStoring.Web.csproj", "FileStoringService/FileStoring.Web/"]

RUN dotnet restore "FileStoringService/FileStoring.Web/FileStoring.Web.csproj"

COPY . .

WORKDIR "/src/FileStoringService/FileStoring.Web"

RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "FileStoring.Web.dll"]