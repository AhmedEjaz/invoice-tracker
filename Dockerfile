# Builds the Angular app and the API, then puts both in one image.

FROM node:22-alpine AS frontend
WORKDIR /src
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend
WORKDIR /src
COPY backend/ ./
RUN dotnet publish InvoiceTracker.Api -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=backend /app ./
COPY --from=frontend /src/dist/invoice-tracker-web/browser ./wwwroot
ENV ASPNETCORE_HTTP_PORTS=10000
ENV ConnectionStrings__Default="Data Source=/tmp/invoices.db"
USER $APP_UID
ENTRYPOINT ["dotnet", "InvoiceTracker.Api.dll"]
