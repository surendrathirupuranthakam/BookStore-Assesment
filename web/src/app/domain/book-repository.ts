import { Book, NewBook } from './book';
import { Genre } from './genre';

export abstract class BookRepository {
  abstract list(genre: Genre | null): Promise<Book[]>;
  abstract add(book: NewBook): Promise<Book>;
}