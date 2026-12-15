import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { Book, BookUpdate, NewBook } from '../domain/book';
import { BookRepository } from '../domain/book-repository';
import { Genre } from '../domain/genre';
import { toError } from './api-error';
import { BookQuery, PagedResult } from '../domain/paged-result';

@Injectable()
export class HttpBookRepository extends BookRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/books';

  async list(query: BookQuery): Promise<PagedResult<Book>> {
    let params = new HttpParams()
      .set('page', query.page)
      .set('pageSize', query.pageSize)
      .set('sortBy', query.sortBy)
      .set('sortDir', query.sortDir);
    if (query.genre) {
      params = params.set('genre', query.genre);
    }
    return firstValueFrom(this.http.get<PagedResult<Book>>(this.baseUrl, { params }));
  }

  async add(book: NewBook): Promise<Book> {
    try {
      return await firstValueFrom(this.http.post<Book>(this.baseUrl, book));
    } catch (err) {
      throw toError(err);
    }
  }

  async update(id: string, changes: BookUpdate): Promise<Book> {
    try {
      return await firstValueFrom(this.http.put<Book>(`${this.baseUrl}/${id}`, changes));
    } catch (err) {
      throw toError(err);
    }
  }

  async remove(id: string): Promise<void> {
    try {
      await firstValueFrom(this.http.delete<void>(`${this.baseUrl}/${id}`));
    } catch (err) {
      throw toError(err);
    }
  }
} 