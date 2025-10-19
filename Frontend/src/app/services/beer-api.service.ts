import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BeerListItem } from '../models/beer-list-item';

@Injectable({
  providedIn: 'root'
})
export class BeerApiService {
  private http: HttpClient = inject(HttpClient);
  private readonly apiUrl = '/api/v1/data';

  /**
   * Fetches the List of Beers from the Backend.
   * 
   * @param sortBy Defines the Sorting Field for the Data.
   * @param sortOrder Defines the Sorting Order for the Data. Can be either 'asc' or 'desc'
   * @param maxPricePerLiter Defines the maximal price per liter, that should be shown.
   * @returns Returns an Observable of BeerListItems
   */
  getBeers(sortBy?: string, sortOrder?: string, maxPricePerLiter?: number): Observable<BeerListItem[]> {
    let params: HttpParams = new HttpParams();

    if (sortBy && sortOrder) {
      params = params.set('sortBy', sortBy);
      params = params.set('sortOrder', sortOrder);
    }

    if (maxPricePerLiter !== undefined)
      params = params.set('maxPricePerLiter', maxPricePerLiter.toString());

    return this.http.get<BeerListItem[]>(this.apiUrl, { params });
  }

  /**
   * Fetches the List of Beer Images from the Backend.
   * 
   * @param sortBy Defines the Sorting Field for the Data.
   * @param sortOrder Defines the Sorting Order for the Data. Can be either 'asc' or 'desc'
   * @param maxPricePerLiter Defines the maximal price per liter, that should be shown.
   * @returns Returns an Observable of strings
   */
  getBeerImages(sortBy?: string, sortOrder?: string, maxPricePerLiter?: number): Observable<string[]> {
    let params: HttpParams = new HttpParams();

    if (sortBy)
      params = params.set('sortBy', sortBy);

    if (sortOrder)
      params = params.set('sortOrder', sortOrder);

    if (maxPricePerLiter !== undefined)
      params = params.set('maxPricePerLiter', maxPricePerLiter.toString());

    return this.http.get<string[]>(`${this.apiUrl}/images`, { params });
  }
}
