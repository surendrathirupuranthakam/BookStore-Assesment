import { Book, BookUpdate, NewBook } from './book';
import { Genre } from './genre';

export abstract class BookRepository {
  abstract list(genre: Genre | null): Promise<Book[]>;
  abstract add(book: NewBook): Promise<Book>;
  abstract update(id: string, changes: BookUpdate): Promise<Book>;
  abstract remove(id: string): Promise<void>;
}