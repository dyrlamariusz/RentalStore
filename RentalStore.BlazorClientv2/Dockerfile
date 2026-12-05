# Build context: repository root (see docker-compose.yml)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG API_URL=http://localhost:5200
WORKDIR /src
COPY . .
# Point the WebAssembly client at the API URL that the browser can reach
RUN printf '{\n  "RentalStoreAPIUrl": "%s"\n}\n' "$API_URL" > RentalStore.BlazorClientv2/wwwroot/appsettings.json \
 && dotnet publish RentalStore.BlazorClientv2/RentalStore.BlazorClientv2.csproj -c Release -o /app/publish

FROM nginx:1.27-alpine AS final
COPY RentalStore.BlazorClientv2/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
EXPOSE 80
