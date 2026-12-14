import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { Book, BookUpdate, NewBook } from '../domain/book';
import { BookRepository } from '../domain/book-repository';
import { Genre } from '../domain/genre';
import { toError } from './api-error';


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

  async list(genre: Genre | null): Promise<Book[]> {
    let params = new HttpParams();
    if (genre) {
      params = params.set('genre', genre);
    }
    const response = await firstValueFrom(this.http.get<PagedResponse<Book>>(this.baseUrl, { params }));
    return response.items;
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