# TripWise

TripWise is a travel planner for Pakistan. You choose a place, a budget and the number of days, and it proposes a complete trip that fits: where to stay, what to eat, how to travel, what to see, and which mobile network and mechanics to rely on. The plan can be saved and downloaded as an offline guide with a map.

For example, two days in Murree for one person with PKR 10,000 gives a day-by-day plan of about PKR 8,800, including transport from Islamabad.

TripWise was built as a Visual Programming Lab project.

## Features

**Visitors**

- Browse 17 destinations across Pakistan, with hotels, restaurants and attractions
- Search by name or region, filter by category, and compare prices

**Signed-in users**

- **Plan a Trip**: a budget-based proposal with costs, a daily schedule, an area map and local services
- **My Trips** and **Saved Places**: keep and manage plans and favourite places
- **Travel Guide**: networks, mechanics, hospitals, fuel, food and emergency numbers for each destination
- **Offline guide**: one HTML file with the map and all contacts, which opens without internet
- Budget planner, itinerary and profile pages

**Administrators**

- A separate Admin Panel with its own login
- Manage destinations, hotels, restaurants, attractions, activities, transport, local services, prices, categories, recommendation rules and users
- Changes appear on the public site immediately

## Technologies used

| Area | Technology |
| --- | --- |
| Language and runtime | C#, .NET 10 |
| Web framework | ASP.NET Core Blazor Web App (static rendering and Interactive Server) |
| Database | MySQL Server 8.0 |
| Data access | Entity Framework Core 9 with Pomelo.EntityFrameworkCore.MySql |
| Accounts | ASP.NET Core Identity with `User` and `Admin` roles |
| User interface | Razor components, Bootstrap 5.3, Bootstrap Icons, custom CSS and JavaScript |
| Maps | SVG maps drawn from OpenStreetMap data |

## Project structure

| Project | Contents |
| --- | --- |
| `TripWise.Domain` | Entities such as `Destination`, `Hotel`, `Trip` and `LocalService` |
| `TripWise.Application` | Placeholder for application logic; it has no features yet |
| `TripWise.Infrastructure` | Database context, migrations, starting data and services, including the trip planner |
| `TripWise.Web` | Public, user and admin pages, login, offline guide and maps |

## Setup

### 1. Install the requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [MySQL Server 8.0](https://dev.mysql.com/downloads/mysql/)
- Git
- Optional: Visual Studio 2026 or Visual Studio Code, and MySQL Workbench

### 2. Get the code

```powershell
git clone https://github.com/mazharali21/Tripwise.git
cd Tripwise
dotnet restore TripWise.slnx
```

### 3. Configure the database

Make sure MySQL is running, then store your connection string as described in [Database configuration](#database-configuration). This step is required, because the repository contains no database password.

### 4. Run the application

```powershell
dotnet run --project TripWise.Web --launch-profile http
```

The first start creates the database and adds the starting data, so it takes a little longer.

### 5. Open the site

| Site | Address |
| --- | --- |
| Public site and user pages | http://tripwise.localhost:5205 |
| Admin Panel | http://admin.tripwise.localhost:5205 |

Browsers resolve `*.localhost` to your own computer, so the hosts file does not need changing.

### 6. Sign in

- **User**: open the login page and choose **Create an account**.
- **Admin**: use the development account set under `AdminAccount` in `TripWise.Web/appsettings.Development.json`. It works only on the Admin Panel.

The two sites have separate logins, so you can use both at the same time.

## Database configuration

TripWise reads the connection string named `DefaultConnection`. Store it with .NET User Secrets, which keeps your password out of the source code. Run this from the repository root with your own MySQL user and password:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=TripWiseDb;User=YOUR_MYSQL_USER;Password=YOUR_PASSWORD;" --project TripWise.Web
```

The MySQL user needs permission to create the `TripWiseDb` database and its tables.

When the application starts, it:

1. Creates `TripWiseDb` if it does not exist and applies any pending migrations.
2. Creates the `User` and `Admin` roles and the configured admin account.
3. Adds the Pakistan travel data if the database has no destinations.
4. Adds the trip planner data once. Later changes made in the Admin Panel are kept.

After changing an entity, create a new migration from the repository root:

```powershell
dotnet tool restore
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet tool run dotnet-ef migrations add MigrationName --project TripWise.Infrastructure --startup-project TripWise.Web --output-dir Data\Migrations
```

## Troubleshooting

| Problem | Solution |
| --- | --- |
| `ERR_CONNECTION_REFUSED` in the browser | The application is not running. Start it with the command in step 4. |
| `Access denied for user` at startup | Check the user name and password in the connection string. |
| `Unable to connect to any of the specified MySQL hosts` | Start the MySQL service and check the port. |
| The build says a file is in use | Stop the running application with `Ctrl+C`, then build again. |
| A user account cannot open the Admin Panel | This is expected. The Admin Panel accepts admin accounts only. |

## Deployment

For a public server, use strong admin credentials and supply the connection string through environment variables or a secret store. Serve the site over HTTPS, and point both the public and the admin host names to the same application.

## Data and credits

- Prices are planning estimates in Pakistani rupees, not quotes.
- Maps and many local services use data © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), available under the Open Database License.
- Mobile network rankings come from [Pakistan Telecommunication Authority surveys](https://www.pta.gov.pk/en/qos-survey).
- Place photos come from Wikimedia Commons. Authors and licences are listed on the site's `/credits` page.
