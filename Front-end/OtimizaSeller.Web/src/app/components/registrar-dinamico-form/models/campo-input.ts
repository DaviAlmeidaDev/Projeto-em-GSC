export type TipoCampo = 'text' | 'number' | 'boolean'

export interface CampoInput {
    nomeCampoReq: string
    nomeCampoExibir: string
    placeholderCampo: string
    typeCampo: TipoCampo
}