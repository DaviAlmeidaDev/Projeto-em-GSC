import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { environment } from '../../../environments/environment.development'
import { Observable } from 'rxjs';

import { OtimizaSellerRes } from '../../models/responses/otimiza-seller-res';
import { DetailsHistoricoVendasRes } from '../../models/responses/details-historico-vendas-res';
import { RegisterHistoricoVendasReq } from '../../models/requests/register-historico-vendas-req';
import { GetHistoricoVendasReq } from '../../models/requests/get-historico-vendas-req';

@Injectable({
    providedIn: 'root'
})

export class ImportarVendasService {
    private apiUrl = `${environment.ApiUrl}/historicovendas/`

    constructor(private http: HttpClient) { }

    register(registerHistoricoVendasReq: RegisterHistoricoVendasReq): Observable<OtimizaSellerRes<DetailsHistoricoVendasRes[]>> {
        return this.http.post<OtimizaSellerRes<DetailsHistoricoVendasRes[]>>(`${this.apiUrl}register`, registerHistoricoVendasReq)
    }

    getdetailsbyids(getHistoricoVendasReq: GetHistoricoVendasReq): Observable<OtimizaSellerRes<DetailsHistoricoVendasRes[]>> {
        const params = new HttpParams()
            .set('idCliente', getHistoricoVendasReq.idCliente)
            .set('idVendaLote', getHistoricoVendasReq.idVendaLote)

        return this.http.get<OtimizaSellerRes<DetailsHistoricoVendasRes[]>>(`${this.apiUrl}getdetailsbyids`, { params })
    }

    remove(getHistoricoVendasReq: GetHistoricoVendasReq): void {
        const params = new HttpParams()
            .set('idCliente', getHistoricoVendasReq.idCliente)
            .set('idVendaLote', getHistoricoVendasReq.idVendaLote)

        this.http.delete(`${this.apiUrl}remove`, { params })
    }
}
