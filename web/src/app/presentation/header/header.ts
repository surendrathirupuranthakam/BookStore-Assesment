import { Component, inject } from '@angular/core';
import { BookStore } from '../../application/book-store';
import { GENRES, Genre } from '../../domain/genre';

@Component({
  selector: 'app-header',
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header {
  protected readonly store = inject(BookStore);
  protected readonly genres = GENRES;

  onGenreChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.store.setGenre(value === '' ? null : (value as Genre));
  }
}