import { Component, inject, signal } from '@angular/core';
import { BookStore } from '../../application/book-store';
import { CatalogSearch } from '../../application/catalog-search';
import { CatalogBook } from '../../domain/catalog-book';
import { GENRES, Genre } from '../../domain/genre';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';

@Component({
  selector: 'app-add-book',
  imports: [ButtonModule, InputTextModule],
  templateUrl: './add-book.html',
  styleUrl: './add-book.css',
})
export class AddBook {
  protected readonly search = inject(CatalogSearch);
  protected readonly store = inject(BookStore);
  protected readonly genres = GENRES;
  protected readonly selected = signal<CatalogBook | null>(null);

  onSearch(event: Event, searchTerm: string): void {
    event.preventDefault();
    this.selected.set(null);
    void this.search.search(searchTerm);
  }

  select(hit: CatalogBook): void {
    this.selected.set(hit);
  }

  cancel(): void {
    this.selected.set(null);
  }

  async onSave(event: Event, genre: string, price: string, stock: string, description: string): Promise<void> {
    event.preventDefault();
    const hit = this.selected();
    if (!hit?.isbn) {
      return;
    }

    const saved = await this.store.addBook({
      title: hit.title,
      author: hit.author,
      isbn: hit.isbn,
      publishedYear: hit.publishedYear,
      coverUrl: hit.coverUrl,
      openLibraryKey: hit.openLibraryKey,
      description: description.trim() || null,
      genre: genre as Genre,
      price: Number(price),
      stock: Number(stock || 0),
    });

    if (saved) {
      this.selected.set(null);
      this.search.reset();
    }
  }
}