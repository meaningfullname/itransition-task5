FROM node:24-alpine AS css
WORKDIR /src
COPY package.json package-lock.json ./
RUN npm ci
COPY src/ src/
RUN npm run css

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/Task5/Task5.csproj .
RUN dotnet restore
COPY src/Task5/ .
COPY --from=css /src/src/Task5/wwwroot/site.css wwwroot/
RUN dotnet publish -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
ENTRYPOINT ["dotnet", "Task5.dll"]
