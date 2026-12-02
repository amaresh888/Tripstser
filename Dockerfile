FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore AirbnbApi/HotelbnbApi.csproj \
    && dotnet restore Tripster_2/Tripster_2.csproj
RUN dotnet publish AirbnbApi/HotelbnbApi.csproj \
    --configuration Release \
    --no-restore \
    --output /out/api
RUN dotnet publish Tripster_2/Tripster_2.csproj \
    --configuration Release \
    --no-restore \
    --output /out/web

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

RUN apt-get update \
    && apt-get install --yes --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /out/api ./api/
COPY --from=build /out/web ./web/
COPY deploy/vercel/start.sh ./start.sh
RUN chmod +x ./start.sh

ENV ASPNETCORE_ENVIRONMENT=Production \
    Hosting__BehindHttpsProxy=true \
    ApiSettings__CoreApiBaseUrl=http://127.0.0.1:5100/

EXPOSE 80
ENTRYPOINT ["/app/start.sh"]
