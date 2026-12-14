import { inject, Injectable, signal } from '@angular/core';
import { CatalogBook } from '../domain/catalog-book';
import { CatalogRepository } from '../domain/catalog-repository';

@Injectable({ providedIn: 'root' })
export class CatalogSearch {
  private readonly catalog = inject(CatalogRepository);

  private readonly _results = signal<CatalogBook[]>([]);
  private readonly _searching = signal(false);
  private readonly _error = signal<string | null>(null);
  private readonly _searched = signal(false);

  readonly results = this._results.asReadonly();
  readonly searching = this._searching.asReadonly();
  readonly error = this._error.asReadonly();
  readonly searched = this._searched.asReadonly();

  async search(searchTerm: string): Promise<void> {
    const term = searchTerm.trim();
    if (!term) {
      return;
    }

    this._searching.set(true);
    this._error.set(null);
    try {
      this._results.set(await this.catalog.search(term, 10));
      this._searched.set(true);
    } catch {
      this._results.set([]);
      this._error.set('Search failed. The catalog may be unavailable, please try again.');
    } finally {
      this._searching.set(false);
    }
  }

  reset(): void {
    this._results.set([]);
    this._error.set(null);
    this._searched.set(false);
  }
}