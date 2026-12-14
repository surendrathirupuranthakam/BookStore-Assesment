export const GENRES = [
  'Biography', 'Children', 'Fantasy', 'Fiction', 'History', 'Mystery', 'NonFiction', 'SciFi',
] as const;

export type Genre = (typeof GENRES)[number];