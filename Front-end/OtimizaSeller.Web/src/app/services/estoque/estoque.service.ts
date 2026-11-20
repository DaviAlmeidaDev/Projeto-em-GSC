import { inject, Injectable, Service } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';


import { environment } from '../../../environments/environment.development';

import { RegisterProdutoReq } from '../../models/requests/register-produto-req';
import { UpdateDetailsProdutoReq } from '../../models/requests/update-details-produto-req';

import { OtimizaSellerRes } from '../../models/responses/otimiza-seller-res';
import { OtimizaSellerPageRes } from '../../models/responses/otimiza-seller-page-res';
import { DetailsProdutoRes } from '../../models/responses/details-produto-res';


@Injectable({
    providedIn: 'root'
})
export class EstoqueService {
    private apiUrl = `${environment.ApiUrl}estoque/`

    constructor(private http: HttpClient) { }

    register(dto: RegisterProdutoReq): Observable<OtimizaSellerRes<DetailsProdutoRes>> {
        return this.http.post<OtimizaSellerRes<DetailsProdutoRes>>(`${this.apiUrl}register`, dto)
    }

    list(idUsuario: number, pageNumber: number): Observable<OtimizaSellerRes<OtimizaSellerPageRes<DetailsProdutoRes>>> {
        const params = new HttpParams()
            .set('idUsuario', idUsuario)
            .set('pageNumber', pageNumber)

        return this.http.get<OtimizaSellerRes<OtimizaSellerPageRes<DetailsProdutoRes>>>(`${this.apiUrl}list`, { params })
    }

    getProdutoDetails(idProduto: number): Observable<OtimizaSellerRes<DetailsProdutoRes>>{
        return this.http.get<OtimizaSellerRes<DetailsProdutoRes>>(`${this.apiUrl}getprodutodetails/${idProduto}`)
    }

    update(dto: UpdateDetailsProdutoReq): Observable<OtimizaSellerRes<DetailsProdutoRes>>{
        return this.http.put<OtimizaSellerRes<DetailsProdutoRes>>(`${this.apiUrl}update`, dto)
    }

    remover(idProduto: number): Observable<OtimizaSellerRes<number>> {
        return this.http.delete<OtimizaSellerRes<number>>(`${this.apiUrl}remove/${idProduto}`)
    }
}
