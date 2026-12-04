# DriveNow

DriveNow is a car rental management app for staff. It was built for the
Full Stack Development 1 CA3 assessment at Dorset College.

## Features

- Staff sign-in and sign-out, with a sign-in check before staff content renders.
- Dashboard showing total cars, available cars, active bookings, and locations.
- Cars list with live search, an availability filter, and add, edit, and delete actions.
- Booking creation with date validation and overlap checks, plus cancellation with confirmation.
- Read-only location search and branch details.
- Loading states and user-facing API errors.

## Run locally

Install the .NET 10 SDK, open a terminal in the project folder, and run:

```powershell
dotnet dev-certs https --trust
dotnet build .\DriveNow.csproj
dotnet run --project .\DriveNow.csproj --launch-profile https --no-build
```

Open the HTTPS address printed in the terminal and select **Log in**.
Use the coursework demo account: username `staff`, password `DriveNow123!`.
The app needs internet access to reach the rental APIs. Refreshing the browser
starts a new Blazor session, so you may need to sign in again.

## Technology and API notes

DriveNow uses a .NET 10 Blazor Web App with Interactive Server rendering,
Bootstrap, and `HttpClient` services for the Cars, Bookings, and Locations APIs
at `https://egolance.com/api/`.

- A booking counts as active from its pickup date up to, but excluding, its return date.
- A car is shown as available when the API marks it available and it has no active booking.
- If the location details endpoint returns 404, the service looks up the branch in the location list. Missing address and phone fields are shown as **Not provided**.

## Author

Sebastian Lopez
