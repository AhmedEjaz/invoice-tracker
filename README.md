# Invoice Tracker

A small web app for freelancers to create invoices, send them and keep track of what has been paid. It has an ASP.NET Core API and an Angular front end.

I built it as a portfolio project to show .NET and Angular working together. The clients and invoices in it are made up.

**[Try the live demo](https://invoice-tracker-lk0c.onrender.com)**. It runs on free hosting, so the first visit can take about a minute to load.

![The invoice list, with totals for outstanding, overdue and paid invoices](docs/invoices.png)

## What it does

- Keeps a list of clients.
- Creates invoices with several lines, and calculates the subtotal, tax and total.
- Moves each invoice from draft to sent to paid, and flags the ones that are overdue.
- Filters invoices by status, and shows how much is outstanding.
- Prints an invoice, or saves it as a PDF, through the browser.

## Built with

- **Back end:** .NET 10, ASP.NET Core Web API, Entity Framework Core, SQLite
- **Front end:** Angular 22, TypeScript, Tailwind CSS

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and [Node.js](https://nodejs.org) 22 or later.

Start the API:

```bash
cd backend
dotnet run --project InvoiceTracker.Api
```

In a second terminal, start the front end:

```bash
cd frontend
npm install
npm start
```

Then open http://localhost:4200. The first run creates the database and adds sample data.

## Live demo setup

The `Dockerfile` builds the Angular app and the API into one site, and `render.yaml` has the settings to run it on [Render](https://render.com).

Setting `DemoMode` to `true` makes it suitable for the public. It shows a banner, puts the sample data back every hour and limits how fast visitors can make changes.

## How the code is organised

The back end follows Clean Architecture. The domain and application projects don't depend on the database or the web framework.

| Project | What is in it |
| --- | --- |
| `InvoiceTracker.Domain` | Invoices, clients and the business rules |
| `InvoiceTracker.Application` | The use cases, such as sending an invoice, and the interfaces they need |
| `InvoiceTracker.Infrastructure` | Entity Framework, the database migrations and the sample data |
| `InvoiceTracker.Api` | The controllers and error handling |

The Angular app is in `frontend/src/app`, with one folder for invoices and one for clients.

## Design decisions

- **The rules live in the `Invoice` class.** Only drafts can be edited or deleted, an invoice needs at least one line before it is sent, and only sent invoices can be marked as paid. Breaking a rule returns a 409 response with a clear message.
- **Overdue is calculated, not stored.** It depends on today's date, so a stored value would go out of date.
- **An invoice gets its number when it is sent.** Deleting a draft therefore leaves no gap in the sequence.
- **Money uses `decimal`, rounded to cents.** The front end shows a preview while you type, but the API calculates the saved amounts.
- **SQLite keeps setup simple.** There is no database server to install.

## API

| Method | Path | Purpose |
| --- | --- | --- |
| GET | `/api/invoices?status=Overdue` | List invoices, with an optional status filter |
| GET | `/api/invoices/summary` | Get the totals |
| GET, PUT, DELETE | `/api/invoices/{id}` | Read, edit or delete an invoice |
| POST | `/api/invoices` | Create a draft |
| POST | `/api/invoices/{id}/send` | Mark as sent and assign a number |
| POST | `/api/invoices/{id}/pay` | Mark as paid |
| GET, POST | `/api/clients` | List or create clients |
| GET, PUT, DELETE | `/api/clients/{id}` | Read, edit or delete a client |

## Limits

This version has no login, so it is meant for one person on their own computer, or as a demo with made-up data. It works in euros only, and "Mark as sent" records the status but doesn't email the client.
