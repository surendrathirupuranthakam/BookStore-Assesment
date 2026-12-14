import { CurrencyPipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { BookStore } from '../../application/book-store';
import { Book } from '../../domain/book';
import { GENRES, Genre } from '../../domain/genre';
import { AddBook } from '../add-book/add-book';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';

@Component({
  selector: 'app-body',
  imports: [CurrencyPipe, AddBook, ButtonModule, InputTextModule],
  templateUrl: './body.html',
  styleUrl: './body.css',
})
export class Body implements OnInit {
  protected readonly store = inject(BookStore);
  protected readonly genres = GENRES;
  protected readonly editing = signal<Book | null>(null);
  ngOnInit(): void {
    void this.store.loadBooks();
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