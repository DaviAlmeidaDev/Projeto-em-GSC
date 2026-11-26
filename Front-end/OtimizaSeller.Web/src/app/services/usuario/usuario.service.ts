import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment.development';

import { OtimizaSellerRes } from '../../models/responses/otimiza-seller-res';
import { DetailsUsuarioRes } from '../../models/responses/details-usuario-res';

import { RegisterUsuarioReq } from '../../models/requests/register-usuario-req';
import { LoginUsuarioReq } from '../../models/requests/login-usuario-req';
import { UpdateDetailsProdutoReq } from '../../models/requests/update-details-produto-req';


@Injectable({
    providedIn: 'root'
})

export class UsuarioService {
    private apiUrl = `${environment.ApiUrl}usuario/`

    constructor(private http: HttpClient) { }

    login(dto: LoginUsuarioReq): Observable<OtimizaSellerRes<string>> {
        return this.http.post<OtimizaSellerRes<string>>(`${this.apiUrl}login`, dto)
    }

    registerCliente(dto: RegisterUsuarioReq): Observable<OtimizaSellerRes<DetailsUsuarioRes>> {
        return this.http.post<OtimizaSellerRes<DetailsUsuarioRes>>(`${this.apiUrl}cliente`, dto)
    }

    getDetails(idUsuario: number): Observable<OtimizaSellerRes<DetailsUsuarioRes>> {
        return this.http.get<OtimizaSellerRes<DetailsUsuarioRes>>(`${this.apiUrl}/${idUsuario}`)
    }

    updateDetails(dto: UpdateDetailsProdutoReq): Observable<OtimizaSellerRes<DetailsUsuarioRes>> {
        return this.http.put<OtimizaSellerRes<DetailsUsuarioRes>>(this.apiUrl, dto)
    }

    remove(idUsuario: number): void {
        this.http.delete(`${this.apiUrl}/${idUsuario}`)
    }
}
