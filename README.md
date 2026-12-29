# Gora Event Styling

Booking and management app for Gora Event Styling. Blazor WebAssembly, .NET 8.

| URL      | What it is                |
|----------|---------------------------|
| `/`      | Landing page              |
| `/book`  | Client booking portal     |
| `/rates`, `/services`, `/portfolio`, `/testimonials`, `/about`, `/contact`, `/faqs`, `/privacy` | Website pages |
| `/admin` | Stylist dashboard         |

## Run it

Needs the **.NET 8 SDK** (the runtime alone is not enough):

```powershell
winget install Microsoft.DotNet.SDK.8
# open a new terminal, then from this folder:
dotnet restore
dotnet test
dotnet run --project src/Gora.Web --launch-profile http
```

Open <http://localhost:5032>.

## Check it works

1. On `/book`, pick **GES 2** and add *Welcome signage*: the total reads **₱2,349**.
2. Press **Book your event now!** with the form empty: validation messages appear.
3. Fill the form and submit: you get a reference and a summary to copy.
4. On `/admin`, the booking is in the queue as **Pending**. Open it, set **Confirmed**, save: the KPIs change.
5. Reload: the change is still there.
6. Untick the promo on `/admin`: the spray badge disappears from `/` and `/book`.

To start over, run `localStorage.clear()` in the browser console and reload.

## How this was scaffolded

For reference; you do not need to run these again.

```powershell
dotnet new sln -n Gora
dotnet new classlib   -n Gora.Core  -o src/Gora.Core    -f net8.0
dotnet new blazorwasm -n Gora.Web   -o src/Gora.Web     -f net8.0 --empty
dotnet new xunit      -n Gora.Tests -o tests/Gora.Tests -f net8.0
dotnet sln add src/Gora.Core src/Gora.Web tests/Gora.Tests
dotnet add src/Gora.Web reference src/Gora.Core
dotnet add tests/Gora.Tests reference src/Gora.Core
dotnet new gitignore
```

## Layout

```
src/Gora.Core/          no browser dependencies
  Models/               Booking, BookingRequest, StylingPackage, ServiceArea, BookingStatus, ...
  Services/             catalog, pricing, promo, rules, repository, metrics, sample data
src/Gora.Web/
  Pages/                website pages, Book (/book), Admin (/admin)
  Components/Client/    PackageSelector, PackageEstimator, BookingForm, BookingConfirmation, PhotoSlot
  Components/Admin/     KpiCard, BookingQueue, BookingDrawer
  Components/Shared/    logo, Facebook link, promo and status badges
  Layout/               ClientLayout, AdminLayout
  Services/             localStorage adapter, brand options
  wwwroot/css/          theme.css (color and font tokens), app.css
tests/Gora.Tests/
```

## Before real use

**This is a working prototype, not ready for live bookings.**

- Data lives in each visitor's own browser. A client's inquiry does **not** reach your
  dashboard from their device. That is why the confirmation screen asks them to send
  the summary on Facebook.
- `/admin` has no sign-in.
- Both need a server: implement `IBookingRepository` against an API with authentication,
  validate and price on the server, and change the registration in `Program.cs`.
  The promo switch (`PromoService`) needs to move there too.

## Things to fill in

| What | Where |
|------|-------|
| Facebook page link and logo image | `src/Gora.Web/wwwroot/appsettings.json` |
| Landing page photos from Canva | `src/Gora.Web/wwwroot/images/` (file names in its README.txt) |
| Add-ons and add-on prices (**placeholders**) | `Services/PackageCatalog.cs` |
| Year the business started | `StartedYear` under `Brand` in `wwwroot/appsettings.json` |
| Which packages include the free spray (currently all three) | `IncludesFreeSpray` in the same file |
| Booking year and notice period (2027, 7 days) | `Services/BookingRules.cs` |

To use a logo, put the file in `src/Gora.Web/wwwroot/` and set `LogoUrl` to its file name.

## .NET version

.NET 8 and .NET 9 both reached end of support on November 10, 2026. Before going live,
move to .NET 10: change `TargetFramework` in the three project files and update the
package versions.

## Automatic inquiry emails

Both forms can email inquiries to the business without the customer pressing Send in Gmail.

1. Open https://web3forms.com, enter the business email under "Create Access Key", and copy the key sent to that inbox.
2. Put it in `src/Gora.Web/wwwroot/appsettings.json` as `Brand:Web3FormsKey`. The key is public by design.
3. Send one test inquiry and check the inbox and spam folder.

Without a key the site keeps the Gmail draft buttons. The Privacy Policy wording switches with the key.

## Security notes

- There is no database, login or online payment. Inquiries are emailed to the business.
- `index.html` sets a Content Security Policy. A new outside script, font or API needs its host added there.
- Forms accept only Gmail addresses and letter-only names. Each browser can auto-send 5 inquiries a day.
- `wwwroot/_headers` adds security headers on Netlify and Cloudflare Pages.
- Turn on 2-Step Verification for the Gmail, Web3Forms and hosting accounts.
- The stylist dashboard was removed. Its files are kept in `backup-admin/`. Sections above that mention `/admin` no longer apply.
- Publish with `dotnet publish src/Gora.Web -c Release`, then upload the `wwwroot` folder from the output.

## Deploy to Vercel

1. In Vercel, choose **Add New → Project** and import this repository.
2. Keep **Root Directory** as the repository root and do not override the build settings. `vercel.json` supplies them.
3. Press **Deploy**. Later pushes to `main` deploy automatically.
4. Send one test inquiry from the live address and check the business inbox.

Vercel's free Hobby plan is for non-commercial use only; a business site needs a paid plan.
