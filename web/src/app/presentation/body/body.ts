import { CurrencyPipe } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { BookStore } from '../../application/book-store';

@Component({
  selector: 'app-body',
  imports: [CurrencyPipe],
  templateUrl: './body.html',
  styleUrl: './body.css',
})
export class Body implements OnInit {
  protected readonly store = inject(BookStore);

  ngOnInit(): void {
    void this.store.loadBooks();
  }
}