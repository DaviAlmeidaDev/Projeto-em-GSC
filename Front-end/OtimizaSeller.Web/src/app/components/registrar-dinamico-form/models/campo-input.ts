export type TipoCampo = 'text' | 'number' 

export interface CampoInput {
    nomeCampoReq: string
    nomeCampoExibir: string
    placeholderCampo: string
    typeCampo: TipoCampo
}