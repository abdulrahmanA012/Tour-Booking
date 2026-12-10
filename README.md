# Tour Booking
Windows Forms (.NET 8) tour booking system with SQL Server.

## Run
1. Open `Tour Booking.sln` in Visual Studio 2022.
2. Database: SQL Server Express (`localhost\SQLEXPRESS`), database `Tour_Booking`. Setup script: `Tour Booking/Database/` (must be added).
3. Server: right-click `TourServer` > Debug > Start New Instance, then press Start (port 5000).
4. Client: start `Tour Booking`, sign in, press Contact Office, connect to `127.0.0.1:5000`. Open two to test multiple clients. From another PC use the server's IP.

## Multithreading and async
Tour Report: Task.Run, Parallel.ForEach with lock, Progress<T>, cancellation, a worker Thread with BeginInvoke.

## Networking
TCP server (several clients, confirmations, broadcast) and client; UTF-8, newline-framed messages.

## Weather
Current Cairo weather from weatherapi.com on the main screen and in the report.
