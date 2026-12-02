# Deploy Tripster to Vercel

Tripster is an ASP.NET Core MVC application. Vercel's Container Runtime (currently
in beta) runs it from the root `Dockerfile`. The container starts the MVC site and
the Airbnb API; the other API projects are not needed because the MVC app now
calls the core API directly.

## Database prerequisites

Vercel containers cannot reach a SQL Server running only on your computer. Use a
SQL Server with a network address reachable from Vercel, and ensure its firewall
allows the connection. The app needs two databases/connection strings:

- `ConnectionStrings__AirbnbDb`: Tripster hotel, booking, user, and payment data.
- `ConnectionStrings__DefaultConnection`: ASP.NET Identity data, distributed
  session cache, and shared Data Protection keys.

Apply the existing EF migrations before deployment:

```powershell
# Install the EF CLI if it is not already available.
dotnet tool install --global dotnet-ef --version 9.0.7

# Set these privately in the shell first; do not commit their values.
# ConnectionStrings__AirbnbDb
# ConnectionStrings__DefaultConnection
dotnet ef database update --project AirbnbApi\HotelbnbApi.csproj
dotnet ef database update --project Tripster_2\Tripster_2.csproj
```

In the Identity database, run
[`deploy/vercel/session-cache.sql`](deploy/vercel/session-cache.sql) once to
create the distributed session table.

Do not put production connection strings or passwords in source control.

## Deploy

1. Push the repository to GitHub and import it into Vercel.
2. Keep the project root set to the repository root. Vercel should detect the
   root `Dockerfile` and select its Container runtime.
3. Add the two SQL connection strings above as Vercel environment variables for
   Production and Preview as appropriate.
4. Deploy. The container runs the core API on an internal loopback port and the
   MVC app on Vercel's `PORT`.

The Docker image sets `Hosting__BehindHttpsProxy=true` because Vercel terminates
public HTTPS before forwarding requests to the container. `ApiSettings__CoreApiBaseUrl`
is also set internally by the image and should not need a Vercel override.

## Local container smoke test

Build and run with Docker Desktop:

```powershell
docker build -t tripster-vercel .
docker run --rm -p 8080:80 `
  -e "ConnectionStrings__AirbnbDb=<reachable-connection-string>" `
  -e "ConnectionStrings__DefaultConnection=<reachable-connection-string>" `
  tripster-vercel
```

Then open `http://localhost:8080`. Use real, reachable SQL databases to verify
login and data operations; the home page alone does not validate database access.
