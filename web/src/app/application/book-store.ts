import { inject, Injectable, signal } from '@angular/core';
import { Book } from '../domain/book';
import { BookRepository } from '../domain/book-repository';
import { Genre } from '../domain/genre';

@Injectable({ providedIn: 'root' })
export class BookStore {
  private readonly repository = inject(BookRepository);

  private readonly _books = signal<Book[]>([]);
  private readonly _loading = signal(false);
  private readonly _error = signal<string | null>(null);
  private readonly _selectedGenre = signal<Genre | null>(null);
  
  readonly selectedGenre = this._selectedGenre.asReadonly();
  readonly books = this._books.asReadonly();
  readonly loading = this._loading.asReadonly();
  readonly error = this._error.asReadonly();

  async loadBooks(): Promise<void> {
    this._loading.set(true);
    this._error.set(null);
    try {
      this._books.set(await this.repository.list(this._selectedGenre()));
    } catch {
      this._error.set('Could not load books. Is the API running?');
    } finally {
      this._loading.set(false);
    }
  }

  setGenre(genre: Genre | null): void {
    this._selectedGenre.set(genre);
    void this.loadBooks();
  }
} 