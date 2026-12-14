import { Provider } from '@angular/core';
import { BookRepository } from '../domain/book-repository';
import { HttpBookRepository } from './http-book-repository';

export const infrastructureProviders: Provider[] = [
  { provide: BookRepository, useClass: HttpBookRepository },
];