# --- Etap 1: build Angular ---
FROM node:20-alpine AS build
WORKDIR /app

# Instalujemy zależności (warstwy cache – tylko gdy package.json się zmieni)
COPY package.json package-lock.json* ./
RUN npm ci

# Kopiujemy źródła i budujemy wersję produkcyjną
COPY . .
RUN npm run build

# --- Etap 2: serwowanie przez nginx ---
FROM nginx:alpine AS runtime

# Kopiujemy zbudowaną aplikację do katalogu nginx
COPY --from=build /app/dist/currency-rates-frontend/browser /usr/share/nginx/html

# Niestandardowa konfiguracja nginx (obsługa Angular routing)
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
