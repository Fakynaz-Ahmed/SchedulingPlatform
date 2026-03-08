## *Mini Scheduling Platform*
 


## 📖 Project Overview
The Mini Scheduling Platform is a simple appointment booking system where service providers can create services and availability slots, and customers can browse services and book appointments. The system is built with .NET Core Web API. It enforces critical business rules like preventing overlapping bookings, validating availability, and restricting cancellations less than 1 hour before the start time.

## ✨ Key Features
- JWT-based authentication
- Role-based access: Customer and Provider
- Service management by providers
- Availability slot management by providers
- Booking creation with conflict checking
- Booking cancellation rules
- Layered Clean Architecture using Onion principles
- Cache memory support for frequently accessed data to improve performance  
- Docker support for easy deployment  
- Frontend folder included for client-side application (HTML, CSS, JS)
  

## 🛠️ Tech Stack
| **Backend** | .NET 8 / ASP.NET Core Web API |

| **Database** | SQL Server (Relational) |

| **ORM** | Entity Framework Core (Code-First) |

| **Security** | JWT Authentication & BCrypt Password Hashing |

| **Documentation** | Swagger (OpenAPI) & Postman |

| **Caching**   | In-Memory Cache (Microsoft.Extensions.Caching.Memory) |

| **Containerization** | Docker |


## 🚀 Getting Started
### *Setup Environment:*

1- Clone repo & restore packages [Git  clone:  https://github.com/Fakynaz-Ahmed/SchedulingPlatform.git]

2- Update DB connection in appsettings.json.

3- Apply migrations.

### *Running with Docker:* ###
1- Make sure Docker is installed

2- Build and run the container

### *Frontend:* ###

1- The SchedulingFrontend folder contains the HTML, CSS, and JS files for the client-side interface.

2- Can be served via any static server (e.g., Nginx, Apache, or VS Code Live Server) and configured to call the API endpoints.
  
### *API Endpoints:*

- POST /api/auth/register – Register

- POST /api/auth/login – Login

- POST /api/services – Create service (Provider)

- GET /api/services – List/search services

- POST /api/availability – Create availability slot (Provider)

- POST /api/bookings – Create booking (Customer)

- GET /api/bookings/my – My bookings

- PUT /api/bookings/{id}/cancel – Cancel booking (1 hour rule)


### *Key Business Rules:*

1. Bookings must be within provider availability

2. No overlapping bookings

3. Providers cannot book own services

4. EndTime auto-calculated from service duration

5. Cancellation restricted to ≥ 1 hour before start
   

### *Assumptions:*

- Users are either Customer or Provider

- Time in UTC

- No email notifications
