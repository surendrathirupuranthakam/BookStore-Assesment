import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CatalogBook } from '../domain/catalog-book';
import { CatalogRepository } from '../domain/catalog-repository';

@Injectable()
export class HttpCatalogRepository extends CatalogRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/catalog/search';

  search(searchTerm: string, maxResults: number): Promise<CatalogBook[]> {
    const params = new HttpParams().set('searchTerm', searchTerm).set('maxResults', maxResults);
    return firstValueFrom(this.http.get<CatalogBook[]>(this.baseUrl, { params }));
  }
}