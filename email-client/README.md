# Email Rate Limit Application

This project contains two parts:

1. **.NET Web API**
2. **Angular Client**

The system allows sending an email to the server and receiving the exact time the request was received.  
The server limits requests to **one request every 3 seconds** and returns **HTTP 429** if the limit is exceeded.

---

## Technologies

Backend:
- .NET Web API
- Swagger
- Rate limiting logic

Frontend:
- Angular
- Reactive Forms
- HttpClient

---

## Backend Setup

1. Open the solution in Visual Studio.
2. Run the API project.
3. Swagger will open automatically.

