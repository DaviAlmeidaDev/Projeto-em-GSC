import { inject, Injectable, Service } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment.development';

import { RegisterProdutoReq } from '../../models/requests/register-produto-req';
import { UpdateDetailsProdutoReq } from '../../models/requests/update-details-produto-req';

import { OtimizaSellerRes } from '../../models/responses/otimiza-seller-res';
import { OtimizaSellerPageRes } from '../../models/responses/otimiza-seller-page-res';
import { DetailsProdutoRes } from '../../models/responses/details-produto-res';
import { Produto } from '../../models/responses/produto';

@Injectable({
    providedIn: 'root'
})
export class EstoqueService {
    private apiUrl = `${environment.ApiUrl}estoque/`

    constructor(private http: HttpClient) { }

    register(dto: RegisterProdutoReq): Observable<OtimizaSellerRes<DetailsProdutoRes>> {
        const token = JSON.parse(localStorage.getItem('logado') || '{}')
        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        })
        return this.http.post<OtimizaSellerRes<DetailsProdutoRes>>(`${this.apiUrl}produto`, dto, { headers })
    }

    list(pageNumber: number): Observable<OtimizaSellerRes<OtimizaSellerPageRes<DetailsProdutoRes>>> {
        const token = JSON.parse(localStorage.getItem('logado') || '{}')
        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        })
        const params = new HttpParams()
            .set('pageNumber', pageNumber)


        return this.http.get<OtimizaSellerRes<OtimizaSellerPageRes<DetailsProdutoRes>>>(`${this.apiUrl}list`, { headers, params })
    }

    getProdutoDetails(idProduto: number): Observable<OtimizaSellerRes<DetailsProdutoRes>> {
        const token = JSON.parse(localStorage.getItem('logado') || '{}')
        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        })
        return this.http.get<OtimizaSellerRes<DetailsProdutoRes>>(`${this.apiUrl}produto/${idProduto}`, { headers })
    }

    getAllProdutosByEstoque(): Observable<OtimizaSellerRes<Produto[]>> {
        const token = JSON.parse(localStorage.getItem('logado') || '{}')
        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        })
        return this.http.get<OtimizaSellerRes<Produto[]>>(`${this.apiUrl}produto`, { headers })
    }

    update(dto: DetailsProdutoRes): Observable<OtimizaSellerRes<DetailsProdutoRes>> {
        const token = JSON.parse(localStorage.getItem('logado') || '{}')
        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        })
        return this.http.put<OtimizaSellerRes<DetailsProdutoRes>>(`${this.apiUrl}produto`, dto, { headers })
    }

    remover(idProduto: number): Observable<OtimizaSellerRes<number>> {
        const token = JSON.parse(localStorage.getItem('logado') || '{}')
        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        })
        return this.http.delete<OtimizaSellerRes<number>>(`${this.apiUrl}produto/${idProduto}`, { headers })
    }
}
