import { inject, Injectable, signal } from '@angular/core';
import { Book, BookUpdate, NewBook } from '../domain/book';
import { BookRepository } from '../domain/book-repository';
import { Genre } from '../domain/genre';

@Injectable({ providedIn: 'root' })
export class BookStore {
  private readonly repository = inject(BookRepository);

  private readonly _books = signal<Book[]>([]);
  private readonly _loading = signal(false);
  private readonly _error = signal<string | null>(null);
  private readonly _selectedGenre = signal<Genre | null>(null);

  private readonly _saving = signal(false);
  private readonly _saveError = signal<string | null>(null);
  readonly saving = this._saving.asReadonly();
  readonly saveError = this._saveError.asReadonly();
  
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

  async addBook(book: NewBook): Promise<boolean> {
    this._saving.set(true);
    this._saveError.set(null);
    try {
      await this.repository.add(book);
      await this.loadBooks();
      return true;
    } catch (err) {
      this._saveError.set(err instanceof Error ? err.message : 'Could not save the book.');
      return false;
    } finally {
      this._saving.set(false);
    }
  }

  async updateBook(id: string, changes: BookUpdate): Promise<boolean> {
    this._saving.set(true);
    this._saveError.set(null);
    try {
      await this.repository.update(id, changes);
      await this.loadBooks();
      return true;
    } catch (err) {
      this._saveError.set(err instanceof Error ? err.message : 'Could not update the book.');
      return false;
    } finally {
      this._saving.set(false);
    }
  }

  async deleteBook(id: string): Promise<void> {
    this._saveError.set(null);
    try {
      await this.repository.remove(id);
      await this.loadBooks();
    } catch (err) {
      this._saveError.set(err instanceof Error ? err.message : 'Could not delete the book.');
    }
  }

  setGenre(genre: Genre | null): void {
    this._selectedGenre.set(genre);
    void this.loadBooks();
  }
} 