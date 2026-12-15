import { CurrencyPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { BookStore } from '../../application/book-store';
import { Book } from '../../domain/book';
import { GENRES, Genre } from '../../domain/genre';
import { AddBook } from '../add-book/add-book';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';
import { SortField } from '../../domain/paged-result';

@Component({
  selector: 'app-body',
  imports: [CurrencyPipe, AddBook, ButtonModule, InputTextModule, TableModule],
  templateUrl: './body.html',
  styleUrl: './body.css',
})

export class Body {
  protected readonly store = inject(BookStore);
  protected readonly genres = GENRES;
  protected readonly editing = signal<Book | null>(null);
  protected readonly first = computed(() => (this.store.query().page - 1) * this.store.query().pageSize);

   onLazyLoad(event: TableLazyLoadEvent): void {
    const pageSize = event.rows ?? 10;
    const page = Math.floor((event.first ?? 0) / pageSize) + 1;
    const sortBy = (typeof event.sortField === 'string' ? event.sortField : 'title') as SortField;
    const sortDir = event.sortOrder === -1 ? 'desc' : 'asc';
    this.store.setQuery({ page, pageSize, sortBy, sortDir });
  }

  startEdit(book: Book): void {
    this.editing.set(book);
  }

  cancelEdit(): void {
    this.editing.set(null);
  }

  async saveEdit(book: Book, genre: string, price: string, stock: string): Promise<void> {
    const saved = await this.store.updateBook(book.id, {
      description: book.description,
      genre: genre as Genre,
      price: Number(price),
      stock: Number(stock || 0),
    });
    if (saved) {
      this.editing.set(null);
    }
  }

  async remove(book: Book): Promise<void> {
    if (confirm(`Delete "${book.title}"?`)) {
      await this.store.deleteBook(book.id);
    }
  }
}