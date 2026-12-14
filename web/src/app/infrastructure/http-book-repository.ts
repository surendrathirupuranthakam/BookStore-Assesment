import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { Book } from '../domain/book';
import { BookRepository } from '../domain/book-repository';

interface PagedResponse<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

@Injectable()
export class HttpBookRepository extends BookRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/books';

  async list(): Promise<Book[]> {
    const response = await firstValueFrom(this.http.get<PagedResponse<Book>>(this.baseUrl));
    return response.items;
  }
}