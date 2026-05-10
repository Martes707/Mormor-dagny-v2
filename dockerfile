FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /app

COPY Api/*.csproj ./

RUN dotnet restore

COPY . .

RUN dotnet publish  Api/Api.csproj -c Release -o /Release

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /Release .

EXPOSE 8080

ENTRYPOINT [ "dotnet","Api.dll" ]