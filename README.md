# Meeting Room Booking System

## Project Description

The **Meeting Room Booking System** is a desktop application developed
to simplify the process of managing meeting rooms and handling room
reservations. It provides a centralized platform where users can view
available rooms, submit booking requests, and track their bookings.
Administrators can manage meeting rooms and review or update booking
requests.

The application is developed using **C# Windows Forms** in **Visual
Studio** and uses **Microsoft SQL Server** for database management. It
is designed with a simple, user-friendly interface and role-based access
for regular users and administrators.

## Main Objectives

-   Make meeting room reservations easier and more organized.
-   Reduce manual work involved in managing room bookings.
-   Allow users to view rooms and manage their own booking requests.
-   Allow administrators to manage rooms and booking records.
-   Store user, room, and booking information in a centralized database.

## Technologies Used

-   **Programming Language:** C#
-   **Application Type:** Windows Forms Desktop Application
-   **IDE:** Visual Studio
-   **Database:** Microsoft SQL Server
-   **Database Name:** `MeetingRoomDB`

## User Roles

### User

-   Register and log in to the application.
-   View the user dashboard.
-   View available meeting rooms.
-   Submit a meeting room booking request.
-   View personal booking records and their statuses.

### Admin

-   Log in through the admin account.
-   View the admin dashboard.
-   Add, update, view, and delete meeting rooms.
-   View and manage booking requests.
-   Update booking statuses.

> Registration is intended for regular user accounts. Admin accounts are
> created separately by the project administrator.

## Application Forms

The planned application structure contains eight forms:

1.  **Login Form** -- Authenticates users and redirects them according
    to their role.
2.  **Registration Form** -- Creates a new regular user account.
3.  **User Dashboard** -- Provides access to user features.
4.  **Admin Dashboard** -- Provides access to administrative features.
5.  **Book Room Form** -- Allows users to submit room booking requests.
6.  **My Bookings Form** -- Displays the logged-in user's booking
    records.
7.  **Manage Rooms Form** -- Allows administrators to manage meeting
    room records.
8.  **Manage Bookings Form** -- Allows administrators to review and
    manage bookings.

## Database Overview

The database is named `MeetingRoomDB` and is organized around these main
tables:

### Users

Stores account information and user roles.

Typical fields: - `UserID` - `FullName` - `Email` - `PasswordHash` -
`Role` - `CreatedAt`

### MeetingRooms

Stores meeting room information.

Typical fields: - `RoomID` - `RoomName` - `Capacity` - `Location` -
`Description` - `IsAvailable`

### Bookings

Stores room reservation requests.

Typical fields: - `BookingID` - `UserID` - `RoomID` - `BookingDate` -
`StartTime` - `EndTime` - `Purpose` - `Status`

The booking records are associated with users and meeting rooms through
their IDs.

## Stored Procedures

The project database includes the following stored procedures:

-   `sp_LoginUser`
-   `sp_RegisterUser`
-   `sp_AddRoom`
-   `sp_UpdateRoom`
-   `sp_DeleteRoom`
-   `sp_GetAllBookings`
-   `sp_GetMyBookings`
-   `sp_GetRooms`
-   `sp_BookRoom`
-   `sp_UpdateBookingStatus`

## How to Run the Project

1.  Open the solution in **Visual Studio**.
2.  Make sure **Microsoft SQL Server** and **SQL Server Management
    Studio (SSMS)** are installed.
3.  Create or restore the database named `MeetingRoomDB`.
4.  Ensure the database tables and stored procedures listed above are
    available.
5.  Update the application's connection string to match your SQL Server
    instance.
6.  Build the solution in Visual Studio.
7.  Run the project.

## Example Project Use

A regular user creates an account, logs in, checks the available meeting
rooms, and submits a booking request by selecting a room, date, time,
and purpose. The user can later check the booking status through **My
Bookings**. An administrator logs in separately, manages room
information, reviews booking requests, and updates their statuses.

## Project Scope

This project focuses on room and booking management for an organization
or institution. It is an academic desktop application and does not
include online payments or commercial room rentals.

## Future Improvements

Possible future enhancements include: - Email notifications for booking
status updates. - Calendar-style room availability view. - Improved
booking conflict validation. - Booking history and usage reports.

------------------------------------------------------------------------

**Project Name:** Meeting Room Booking System\
**Platform:** Windows Desktop\
**Developed With:** C# Windows Forms and Microsoft SQL Server
