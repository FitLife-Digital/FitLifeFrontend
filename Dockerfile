FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["FitLifeFrontend/FitLifeFrontend.csproj", "FitLifeFrontend/"]
RUN dotnet restore "FitLifeFrontend/FitLifeFrontend.csproj"

COPY . .
WORKDIR "/src/FitLifeFrontend"
RUN dotnet publish "FitLifeFrontend.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM nginx:alpine AS final
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
EXPOSE 80