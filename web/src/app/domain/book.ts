import { Genre } from './genre';

export interface Book {
  id: string;
  title: string;
  author: string;
  isbn: string;
  publishedYear: number | null;
  coverUrl: string | null;
  openLibraryKey: string;
  description: string | null;
  genre: Genre;
  price: number;
  stock: number;
}

export type NewBook = Omit<Book, 'id'>;
export type BookUpdate = Pick<Book, 'description' | 'genre' | 'price' | 'stock'>;