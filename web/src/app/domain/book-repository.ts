import { Book } from './book';

export abstract class BookRepository {
  abstract list(): Promise<Book[]>;
}