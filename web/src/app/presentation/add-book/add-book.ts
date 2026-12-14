import { Component, inject } from '@angular/core';
import { CatalogSearch } from '../../application/catalog-search';

@Component({
  selector: 'app-add-book',
  templateUrl: './add-book.html',
  styleUrl: './add-book.css',
})
export class AddBook {
  protected readonly search = inject(CatalogSearch);

  onSearch(event: Event, searchTerm: string): void {
    event.preventDefault();
    void this.search.search(searchTerm);
  }
}