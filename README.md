# Book Store

## Running it from a clean clone

Prerequisites: .NET SDK 10.0.x and Node.js 24 or newer.

```bash
git clone https://github.com/surendrathirupuranthakam/BookStore-Assesment.git
cd BookStore-Assesment
```

Terminal 1, the API (creates and migrates `bookstore.db` on first start):

```bash
cd api
dotnet run --project src/BookStore.Api
# Now listening on: http://localhost:5116
```

Terminal 2, the client (proxies `/api/*` to port 5116, so no CORS setup is needed):

```bash
cd web
npm install
npm start
# open http://localhost:4200
```

Useful URLs once both are up:
http://localhost:4200 | the app
http://localhost:5116/openapi/v1.json | OpenAPI document for the API
`api/src/BookStore.Api/BookStore.Api.http` | ready-made requests for every endpoint, open filem in vs code and click on send requests

## How the add-book flow works

1. The user types a title, author or ISBN in the client.
2. The client calls `GET /api/catalog/search`. The API proxies the call to
   Open Library, normalises the results and returns them. The browser never
   talks to Open Library directly.
3. The user picks one result and enters genre, price and stock.
4. The client calls `POST /api/books` with the catalog fields plus the store
   fields. The API validates, rejects duplicates by Open Library key or ISBN,
   and saves the row. Nothing is fetched from Open Library on save or on any
   later read.

## API

### Endpoints
GET | `/api/catalog/search?searchTerm=&maxResults=` 
GET | `/api/books?genre=&page=&pageSize=&sortBy=&sortDir=` 
GET | `/api/books/{id}` 
POST | `/api/books` 
PUT | `/api/books/{id}`
DELETE | `/api/books/{id}`

Errors :
invalid input (empty title, negative price, unknown genre, blank search term) | 400
book id does not exist | 404
same Open Library key or ISBN already in the store | 409
Open Library timed out or is unreachable | 503
anything unexpected | 500 with a generic message, full detail in the log

### Structure

```
api/
  src/
    BookStore.Domain/          entities and rules, no dependencies
      BookAggregate/           Book, CatalogDetails, AdditionalDetails, Genre
      Common/                  DomainException, DomainArgumentException
    BookStore.Application/     use-cases, depends on Domain only
      Abstractions/            ports: IBookStoreDbContext, IBookCatalog
      Messaging/               IRequest, IRequestHandler, IRequestMiddleware, ISender, Mediator
      Middleware/              LoggingMiddleware
      Exceptions/              BookAlreadyExists, BookNotFound, CatalogUnavailable
      Features/
        Books/GetBooks, GetBookById, AddBook, UpdateBook, DeleteBook
        Catalog/SearchCatalog
    BookStore.Infrastructure/  adapters, depends on Application and Domain
      Data/                    BookStoreDbContext, configurations, migrations
      OpenLibrary/             OpenLibraryClient (the only class that knows Open Library)
    BookStore.Api/             composition root and HTTP surface
      Endpoints/               BooksEndpoints, CatalogEndpoints
      Errors/                  GlobalExceptionHandler
  tests/
    BookStore.Application.Tests/
```

Clean Architecture is enforced by project references: Domain references
nothing, Application references Domain, Infrastructure references Application,
and the Api project is the only one that references everything. Inside
Application the code is organised by feature slice rather than by technical
type, so everything about adding a book lives in `Features/Books/AddBook`.

## Web client

### Structure

```
web/src/app/
  domain/            plain TypeScript, no Angular or RxJS imports
    book.ts          Book, NewBook, BookUpdate
    genre.ts         the fixed genre list and Genre type
    catalog-book.ts  one search result
    book-repository.ts, catalog-repository.ts   abstract classes used as ports
  application/       use-cases and state, depends on domain only
    book-store.ts    books, loading, error, selected genre; load/add/update/delete
    catalog-search.ts  results, searching, error, searched
  infrastructure/    the only layer that knows HttpClient and URLs
    http-book-repository.ts, http-catalog-repository.ts
    api-error.ts     turns Problem Details into an Error with the API's message
    providers.ts     { provide: BookRepository, useClass: HttpBookRepository }, ...
  presentation/
    header/          title and genre dropdown
    body/            the grid, inline edit and delete, hosts add-book
    add-book/        search, pick a result, enter store fields, save
    footer/
  app.ts             renders exactly <app-header /> <app-body /> <app-footer />
```
