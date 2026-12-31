# User Management

Registration, sign in and a user table with a toolbar. iLearning task 5, ASP.NET Core (.NET 10), EF Core, PostgreSQL, Tailwind CSS with daisyUI.

## Run

```
docker compose up --build
```

- http://localhost:8080 - the app
- http://localhost:8025 - test mailbox, confirmation e-mails arrive here

## E-mail uniqueness

It is guaranteed by the database: `IX_Users_Email` is a unique index on a `citext` column, so `A@x.com` and `a@x.com` are the same address. The app doesn't look for duplicates before saving, it catches the index violation in `Register.cshtml.cs`.

## Settings

| Variable | Example |
| --- | --- |
| `ConnectionStrings__Default` | `Host=...;Database=...;Username=...;Password=...` |
| `Smtp__Host`, `Smtp__Port` | `smtp-relay.brevo.com`, `2525` |
| `Smtp__User`, `Smtp__Password` | SMTP login |
| `Smtp__From` | sender address |

Without the `Smtp__*` variables confirmation links are written to the log. Tables are created on the first start.
