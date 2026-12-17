# FitLifeFrontend

User-facing **Blazor WebAssembly (.NET 10)** web application for **FitLife Digital**. Provides a Danish-language interface for browsing the class schedule, checking real-time spot availability, booking and cancelling classes, viewing membership status, and managing classes, rosters, members, and user accounts.

## Features & Pages

| Route | Page | Access | Description |
| :--- | :--- | :--- | :--- |
| `/` | `Home.razor` | Public (booking requires `Member` + active membership) | Cross-center class schedule with center/upcoming filters, live availability badges, `MembershipBanner`, booking/cancellation, and trainer roster shortcut |
| `/login` | `Login.razor` | Public | Email/password login form with client-side validation (`DataAnnotationsValidator`); shows logout state when already signed in |
| `/bookings` | `Bookings.razor` | Authenticated (`AuthorizeView`) | Membership summary card and active bookings list sorted by start time, with cancellation before class start |
| `/trainer` | `Trainer.razor` | `Trainer`, `Admin` | Create new classes (trainers auto-assign themselves; admins pick a trainer), filter classes (center, trainer, own, upcoming), and inspect participant rosters (with optional cancelled bookings). Supports `?classId=<id>` |
| `/admin` | `Admin.razor` | `Admin` | Tabbed management console for **creating users** (`Member`, `Trainer`, `Admin`), **managing members** (search, filter, edit, status change, delete), **managing user accounts** (search, role filter, delete), and **managing classes** (create, delete) |

> **UI Language & Design:** The interface is in Danish (`<html lang="da">`), built on Bootstrap 5 with a custom CSS design system (`wwwroot/css/app.css`) and Google Fonts (`IBM Plex Sans`, `Plus Jakarta Sans`). Responsive navigation collapses into a mobile menu below `768px`.

## Architecture & Tech Stack

| Component | Details |
| :--- | :--- |
| **Framework** | Blazor WebAssembly (`net10.0`, `Microsoft.NET.Sdk.BlazorWebAssembly`) |
| **Auth** | `Microsoft.AspNetCore.Components.Authorization` (`10.0.*`) + custom `FitLifeAuthStateProvider` |
| **HTTP Clients** | Typed `HttpClient`s via `Microsoft.Extensions.Http` (`11.0.1`) with `BearerTokenHandler` |
| **Serialization** | `System.Text.Json` (`JsonSerializerDefaults.Web`) + `JsonStringEnumConverter` (string enums) |
| **Error Handling** | `ServiceClientBase.EnsureSuccessAsync` parses `ApiProblemDetails` into `ApiException` |
| **Hosting (Docker)** | Multi-stage `.NET 10` publish served by `nginx:alpine` with SPA fallback routing |

### Authentication Flow (`FitLifeFrontend/Auth/`)

1. **`TokenStore`** (singleton) stores the JWT and expiration timestamp in browser `localStorage` under key `fitlife.auth.token`, subtracting a 30-second safety buffer from `expiresIn`. Expired tokens are cleared on initialization.
2. **`BearerTokenHandler`** (`DelegatingHandler`) initializes `TokenStore` and attaches `Authorization: Bearer <token>` to outgoing requests across all service clients.
3. **`FitLifeAuthStateProvider`** calls `GET api/auth/me` to populate `ClaimsPrincipal` (`NameIdentifier`, `Name`, `Email`, `Role`, and optional `memberId`). A `401 Unauthorized` response clears the stored token; missing tokens or request failures fall back to an anonymous state.

### Backend API Clients (`FitLifeFrontend/Clients/`)

All four typed clients inherit from `ServiceClientBase` and communicate directly with the configured gateway endpoints (using browser CORS):

| Client | Methods / Endpoints Used |
| :--- | :--- |
| **`IAuthClient`** | `POST api/auth/login`, `GET api/auth/me`, `GET api/auth/users`, `POST api/auth/users`, `DELETE api/auth/users/{userId}` |
| **`IMemberClient`** | `GET api/members/me`, `GET api/members/{memberId}`, `GET api/members/{memberId}/membership`, `GET api/members`, `POST api/members`, `PUT api/members/{memberId}`, `PATCH api/members/{memberId}/membership`, `DELETE api/members/{memberId}` |
| **`IClassClient`** | `GET api/classes` (`center`, `from`, `to`), `GET api/classes/{classId}`, `POST api/classes`, `DELETE api/classes/{classId}` |
| **`IBookingClient`** | `GET api/bookings/classes/{classId}/availability`, `GET api/bookings/me` (`status`), `GET api/bookings` (`classId`, `status`), `POST api/bookings`, `POST api/bookings/{bookingId}/cancel` |

`Home.razor` and `Bookings.razor` translate specific API error codes into Danish feedback messages: `CLASS_FULL`, `ALREADY_BOOKED`, `MEMBERSHIP_INACTIVE`, `CLASS_ALREADY_STARTED`, and `NOT_YOUR_BOOKING`.

### Cross-Service Flows in `Admin.razor`

* **Create Member user:** Calls `MemberService` (`POST api/members`) first, then `AuthService` (`POST api/auth/users`) with the returned `memberId`. If account creation fails, it performs a best-effort rollback by calling `DELETE api/members/{memberId}`.
* **Delete Member:** Calls `MemberService` (`DELETE api/members/{memberId}` — triggering the backend `MemberDeleted` event), then removes the linked login account in `AuthService` if present.

## Configuration

Service URLs are read from `wwwroot/appsettings.json` (and `wwwroot/appsettings.Development.json` in `Development`) under `ServiceEndpoints`:

```json
{
  "ServiceEndpoints": {
    "AuthService": "http://localhost:8080",
    "MemberService": "http://localhost:8080",
    "ClassService": "http://localhost:8080",
    "BookingService": "http://localhost:8080"
  }
}
```

> **Note:** Both `wwwroot/appsettings.json` and `wwwroot/appsettings.Development.json` currently point to `http://4.235.89.197:8080` (the deployed API gateway). Update these values to `http://localhost:8080` when running against the local `FitlifeInfrastruktur` Docker Compose stack. Because Blazor WebAssembly serves `appsettings.json` as a static browser file, changes require a rebuild or mounting an overridden file into the container.

## Local Development

**Prerequisites:** .NET 10 SDK and a running backend gateway (or all four microservices with CORS enabled).

```bash
# Restore and build
dotnet restore FitLifeFrontend/FitLifeFrontend.csproj
dotnet build FitLifeFrontend/FitLifeFrontend.csproj --no-restore

# Run locally (HTTP: http://localhost:5009, HTTPS: https://localhost:7192)
dotnet run --project FitLifeFrontend/FitLifeFrontend.csproj
```

### Docker

The `Dockerfile` publishes the app in Release mode using `mcr.microsoft.com/dotnet/sdk:10.0` and serves the static output via `nginx:alpine` on port `80`. `nginx.conf` provides SPA fallback routing (`try_files $uri $uri/ /index.html;`) so deep links such as `/bookings`, `/trainer`, and `/admin` work on page reload. It does **not** proxy `/api/*` requests.

```bash
docker build -t fitlife-frontend .
docker run -p 80:80 fitlife-frontend
```

When orchestrated via `FitlifeInfrastruktur`, the frontend is accessible at `http://localhost` (host port `80` → container port `80`).

## Project Structure

```text
FitLifeFrontend/
├── FitLifeFrontend/
│   ├── Auth/                 # TokenStore, BearerTokenHandler, FitLifeAuthStateProvider
│   ├── Clients/              # ApiException, ServiceClientBase, typed API clients
│   ├── Components/           # MembershipBanner.razor
│   ├── Layout/               # MainLayout, NavMenu (+ scoped CSS)
│   ├── Models/               # DTO records, DomainEnums, ApiProblemDetails
│   ├── Pages/                # Home, Login, Bookings, Trainer, Admin
│   ├── Properties/           # launchSettings.json
│   ├── wwwroot/              # appsettings*.json, index.html, css/app.css, icons
│   ├── App.razor
│   ├── FitLifeFrontend.csproj
│   └── Program.cs
├── Dockerfile
├── nginx.conf
└── README.md
```

## Known Limitations / Notes

* **JWT storage & transport:** Access tokens are stored in browser `localStorage` and the currently committed `appsettings*.json` files use plain `http://`. For production, serve both the frontend and API gateway over HTTPS and consider hardening token storage against XSS.
* **No automated tests or CI workflow:** This repository does not currently include unit/component tests or a `.github/workflows/` pipeline.
* **Hardcoded center list:** The default center options (`Aarhus C`, `Viby J`, `Aalborg`, `Odense`, `København K`, `Silkeborg`) are duplicated across `Home.razor`, `Trainer.razor`, and `Admin.razor`.
* **Availability fallback:** If `GET api/bookings/classes/{classId}/availability` fails for an individual class on `Home.razor`, the UI falls back to displaying `item.Capacity` as available spots.
* **Plain-text API errors:** `ServiceClientBase` parses JSON `ApiProblemDetails`, so backends returning plain-text error bodies (such as `MemberService` on `409 Conflict` / `400 Bad Request`) fall back to generic `API-fejl (<status>)` messages.
* **Template leftovers:** `wwwroot/sample-data/weather.json` and the unused named `HttpClient("AdminApi")` registration in `Program.cs` remain in the project.
