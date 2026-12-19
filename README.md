# زحمة (Zahma)

A hackathon prototype built for [Cosmo Hacks](https://cosmohacks.devpost.com/).

The person setting a section assignment sees the deadline clash they are about to
create before publishing, and gets an alternative slot calculated across the whole
cohort.

Students and the instructors or TAs who set their deadlines are the people this is
meant for. The name زحمة ("crowding", in Egyptian Arabic) is a working title.

## Status: early prototype

This repository is a starting point, not a working product. Right now it contains:

- a minimal ASP.NET Core Web API with a `/health` endpoint and a `/` endpoint that
  describes the service,
- one xUnit test that calls `/health` in-process,
- a GitHub Actions workflow that restores, builds and tests on every push and pull
  request.

Not built yet: the clash detection itself, the cohort-level alternative slot search,
any database, and any UI. There is no SQL Server schema in this repository.

## Stack

- C# / .NET 10 (`net10.0`), ASP.NET Core minimal API
- SQL Server planned, not yet wired up
- xUnit for tests
- GitHub Actions for CI

## Requirements

.NET SDK 10.0 or later. The project targets `net10.0` because that is the SDK in use
on the development machine and a current LTS release.

## Run

```bash
dotnet run --project src/Zahma.Api
```

Then open the URL printed in the console, with `/health` on the end
(by default `http://localhost:5000/health`).

## Build and test

```bash
dotnet restore Zahma.sln
dotnet build Zahma.sln
dotnet test Zahma.sln
```

## Layout

```
src/Zahma.Api/            ASP.NET Core Web API
tests/Zahma.Api.Tests/    xUnit tests
.github/workflows/ci.yml  Restore, build, test on push and pull request
```
