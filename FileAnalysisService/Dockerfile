FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["FileAnalysisService/FileAnalysis.Entities/FileAnalysis.Entities.csproj", "FileAnalysisService/FileAnalysis.Entities/"]
COPY ["FileAnalysisService/FileAnalysis.Infrastructure/FileAnalysis.Infrastructure.csproj", "FileAnalysisService/FileAnalysis.Infrastructure/"]
COPY ["FileAnalysisService/FileAnalysis.UseCases/FileAnalysis.UseCases.csproj", "FileAnalysisService/FileAnalysis.UseCases/"]
COPY ["FileAnalysisService/FileAnalysis.Web/FileAnalysis.Web.csproj", "FileAnalysisService/FileAnalysis.Web/"]

RUN dotnet restore "FileAnalysisService/FileAnalysis.Web/FileAnalysis.Web.csproj"

COPY . .

WORKDIR "/src/FileAnalysisService/FileAnalysis.Web"

RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "FileAnalysis.Web.dll"]