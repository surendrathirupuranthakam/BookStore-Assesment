import { Provider } from '@angular/core';
import { BookRepository } from '../domain/book-repository';
import { HttpBookRepository } from './http-book-repository';
import { CatalogRepository } from '../domain/catalog-repository';
import { HttpCatalogRepository } from './http-catalog-repository';

export const infrastructureProviders: Provider[] = [
  { provide: BookRepository, useClass: HttpBookRepository },
  { provide: CatalogRepository, useClass: HttpCatalogRepository },
];