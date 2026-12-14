import { CatalogBook } from './catalog-book';

export abstract class CatalogRepository {
  abstract search(searchTerm: string, maxResults: number): Promise<CatalogBook[]>;
}