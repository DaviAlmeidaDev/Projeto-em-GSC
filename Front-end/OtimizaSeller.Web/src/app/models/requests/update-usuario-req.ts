export interface UpdateUsuarioReq {
    idCliente: number
    nome?: string
    email?: string
    senha?: string
    confirmaSenha?: string
    ativo?: boolean
}