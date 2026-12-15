import { Genre } from './genre';

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export type SortField = 'title' | 'author' | 'price';
export type SortDirection = 'asc' | 'desc';

export interface BookQuery {
  genre: Genre | null;
  page: number;
  pageSize: number;
  sortBy: SortField;
  sortDir: SortDirection;
}