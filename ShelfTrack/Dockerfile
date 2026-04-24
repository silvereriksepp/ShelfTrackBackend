FROM mcr.microsoft.com/dotnet/sdk:latest AS build
WORKDIR /app

# Copy solution file
COPY *.sln ./

# Copy all .csproj files for each project (needed for restore)
COPY App.BLL/App.BLL.csproj App.BLL/
COPY App.BLL.DTO/App.BLL.DTO.csproj App.BLL.DTO/
COPY App.BLL.Interfaces/App.BLL.Interfaces.csproj App.BLL.Interfaces/
COPY App.DAL.DTO/App.DAL.DTO.csproj App.DAL.DTO/
COPY App.DAL.EF/App.DAL.EF.csproj App.DAL.EF/
COPY App.DAL.Interfaces/App.DAL.Interfaces.csproj App.DAL.Interfaces/
COPY App.Domain/App.Domain.csproj App.Domain/
COPY App.DTO/App.DTO.csproj App.DTO/
COPY App.Resources/App.Resources.csproj App.Resources/
COPY App.Test/App.Test.csproj App.Test/
COPY Base.BLL/Base.BLL.csproj Base.BLL/
COPY Base.BLL.Interfaces/Base.BLL.Interfaces.csproj Base.BLL.Interfaces/
COPY Base.DAL.EF/Base.DAL.EF.csproj Base.DAL.EF/
COPY Base.DAL.Interfaces/Base.DAL.Interfaces.csproj Base.DAL.Interfaces/
COPY Base.Domain/Base.Domain.csproj Base.Domain/
COPY Base.Helpers/Base.Helpers.csproj Base.Helpers/
COPY Base.Interfaces/Base.Interfaces.csproj Base.Interfaces/
COPY Base.Resources/Base.Resources.csproj Base.Resources/
COPY WebApp/WebApp.csproj WebApp/

# Restore dependencies
RUN dotnet restore

# Copy all source code (recursively)
COPY App.BLL/ App.BLL/
COPY App.BLL.DTO/ App.BLL.DTO/
COPY App.BLL.Interfaces/ App.BLL.Interfaces/
COPY App.DAL.DTO/ App.DAL.DTO/
COPY App.DAL.EF/ App.DAL.EF/
COPY App.DAL.Interfaces/ App.DAL.Interfaces/
COPY App.Domain/ App.Domain/
COPY App.DTO/ App.DTO/
COPY App.Resources/ App.Resources/
COPY App.Test/ App.Test/
COPY Base.BLL/ Base.BLL/
COPY Base.BLL.Interfaces/ Base.BLL.Interfaces/
COPY Base.DAL.EF/ Base.DAL.EF/
COPY Base.DAL.Interfaces/ Base.DAL.Interfaces/
COPY Base.Domain/ Base.Domain/
COPY Base.Helpers/ Base.Helpers/
COPY Base.Interfaces/ Base.Interfaces/
COPY Base.Resources/ Base.Resources/
COPY WebApp/ WebApp/

# Set working directory to WebApp and publish
WORKDIR /app/WebApp
RUN dotnet publish -c Release -o out

# TODO - Run tests and stop if fail

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
EXPOSE 80
EXPOSE 8080
COPY --from=build /app/WebApp/out ./
ENV ConnectionStrings:DefaultConnection="Host=host.docker.internal;Port=5432;Database=postgres;Username=postgres;Password=postgres"
ENTRYPOINT ["dotnet", "WebApp.dll"]
