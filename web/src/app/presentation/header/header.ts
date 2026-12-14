import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SelectModule } from 'primeng/select';
import { BookStore } from '../../application/book-store';
import { GENRES } from '../../domain/genre';

@Component({
  selector: 'app-header',
  imports: [FormsModule, SelectModule],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header {
  protected readonly store = inject(BookStore);
  protected readonly genres = [...GENRES];
}