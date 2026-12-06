import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { environment } from '../../../environments/environment.development'
import { Observable } from 'rxjs';

import { OtimizaSellerRes } from '../../models/responses/otimiza-seller-res';
import { OtimizaSellerPageRes } from '../../models/responses/otimiza-seller-page-res';
import { DetailsHistoricoVendasRes } from '../../models/responses/details-historico-vendas-res';
import { RegisterHistoricoVendasReq } from '../../models/requests/register-historico-vendas-req';
import { GetHistoricoVendasReq } from '../../models/requests/get-historico-vendas-req';
import { DetailsHistoricoVendasLoteRes } from '../../models/responses/details-historico-vendas-lote-res';
import { PrevisaoCompletaRes } from '../../models/responses/previsao-completa';

@Injectable({
    providedIn: 'root'
})

export class ImportarVendasService {
    private apiUrl = `${environment.ApiUrl}historicovenda/`

    constructor(private http: HttpClient) { }

    register(formData: FormData): Observable<OtimizaSellerRes<DetailsHistoricoVendasRes[]>> {
        const token = JSON.parse(localStorage.getItem('logado') || '{}')
        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        })

        return this.http.post<OtimizaSellerRes<DetailsHistoricoVendasRes[]>>(`${this.apiUrl}importar`, formData, { headers })
    }

    getdetailsbyids(getHistoricoVendasReq: GetHistoricoVendasReq): Observable<OtimizaSellerRes<DetailsHistoricoVendasRes[]>> {
        const params = new HttpParams()
            .set('idCliente', getHistoricoVendasReq.idCliente)
            .set('idVendaLote', getHistoricoVendasReq.idVendaLote)
        const token = JSON.parse(localStorage.getItem('logado') || '{}')
        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        })

        return this.http.get<OtimizaSellerRes<DetailsHistoricoVendasRes[]>>(`${this.apiUrl}`, { headers, params })
    }

    getallbatchsdetailsbyid(pageNumber: number): Observable<OtimizaSellerRes<OtimizaSellerPageRes<DetailsHistoricoVendasLoteRes>>> {
        const params = new HttpParams()
            .set('pageNumber', pageNumber)
        const token = JSON.parse(localStorage.getItem('logado') || '{}')
        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        })

        return this.http.get<OtimizaSellerRes<OtimizaSellerPageRes<DetailsHistoricoVendasLoteRes>>>(`${this.apiUrl}batch`, { headers, params })
    }

    gerarPrevisaoProduto(idProduto: number): Observable<OtimizaSellerRes<PrevisaoCompletaRes>> {
        const params = new HttpParams().set('idProduto', idProduto)
        const token = JSON.parse(localStorage.getItem('logado') || '{}')
        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        })

        return this.http.get<OtimizaSellerRes<PrevisaoCompletaRes>>(`${this.apiUrl}previsao`, { headers, params })
    }

    remove(idVendaLote: number): Observable<void> {
        const token = JSON.parse(localStorage.getItem('logado') || '{}')
        const headers = new HttpHeaders({
            Authorization: `Bearer ${token}`
        })
        return this.http.delete<void>(`${this.apiUrl}${idVendaLote}`, { headers })
    }
}
