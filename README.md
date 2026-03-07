*Mini Scheduling Platform*

Overview
A simple appointment booking system where providers create services and availability slots, and customers book appointments.
Built with .NET Core Web API and React (or HTML/JS). Enforces booking rules, prevents conflicts, and supports JWT authentication.
----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Tech Stack:
Backend: ASP.NET Core, Entity Framework Core, SQL Server, JWT

Setup:
1- Clone repo & restore packages

2- Update DB connection in appsettings.json.

3- Apply migrations:


API Endpoints:

. POST /api/auth/register – Register

. POST /api/auth/login – Login

. POST /api/services – Create service (Provider)

. GET /api/services – List/search services

. POST /api/availability – Create availability slot (Provider)

. POST /api/bookings – Create booking (Customer)

. GET /api/bookings/my – My bookings

. PUT /api/bookings/{id}/cancel – Cancel booking (1 hour rule)


Key Business Rules:

1. Bookings must be within provider availability

2. No overlapping bookings

3. Providers cannot book own services

4. EndTime auto-calculated from service duration

5. Cancellation restricted to ≥ 1 hour before start
   

Assumptions:

. Users are either Customer or Provider

. Time in UTC

. No email notifications
