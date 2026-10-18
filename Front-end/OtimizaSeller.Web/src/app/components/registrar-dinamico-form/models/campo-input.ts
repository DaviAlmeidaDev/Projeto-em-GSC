export type TipoCampo = 'text' | 'number' 

export interface CampoInput {
    nomeCampo: string
    placeholderCampo: string
    typeCampo: TipoCampo
}