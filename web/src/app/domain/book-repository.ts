import { Book } from './book';
import { Genre } from './genre';

export abstract class BookRepository {
  abstract list(genre: Genre | null): Promise<Book[]>;
}