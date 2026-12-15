import { Book, BookUpdate, NewBook } from './book';
import { Genre } from './genre';
import { BookQuery, PagedResult } from './paged-result';

export abstract class BookRepository {
  abstract add(book: NewBook): Promise<Book>;
  abstract update(id: string, changes: BookUpdate): Promise<Book>;
  abstract remove(id: string): Promise<void>;
  abstract list(query: BookQuery): Promise<PagedResult<Book>>;
}