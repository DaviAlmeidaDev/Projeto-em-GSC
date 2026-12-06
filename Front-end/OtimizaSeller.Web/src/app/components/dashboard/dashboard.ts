import { Component, input, signal, output, computed } from '@angular/core';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration } from 'chart.js'

import { PrevisaoCompletaRes } from '../../models/responses/previsao-completa';
import { SelecaoId } from './models/selecaoid';
@Component({
  imports: [BaseChartDirective],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard {

  dadosPrevisao = input<PrevisaoCompletaRes>()
  dadosSelecao = input<SelecaoId[]>();

  dados = computed<ChartConfiguration<'line'>['data']>(() => {
    const normais = this.dadosPrevisao()?.dadosNormais ?? [];
    const regressao = this.dadosPrevisao()?.regressaoLinear ?? [];

    const vendasReais = normais.map(d => d.numeroVenda);

    const regressaoConectada: (number | null)[] = [
      ...normais.slice(0, -1).map(() => null),
      normais.length ? normais[normais.length - 1].numeroVenda : null,
      ...regressao.map(d => d.numeroVenda),
    ];

    const labelsReais = normais.map((_, i) => `Dia ${i + 1}`); // AJUSTE: troque por d.data se existir
    const labelsPrevisao = regressao.map((_, i) => `+${i + 1}d`);
    const labels = [...labelsReais, ...labelsPrevisao];

    return {
      labels,
      datasets: [
        {
          label: 'Vendas reais',
          data: vendasReais,
          borderColor: '#474d59',
          backgroundColor: '#53565c',
          borderWidth: 3,
          pointRadius: 4,
          pointHoverRadius: 6,
          tension: 0.13
        },
        {
          label: 'Previsão (próximos 7 dias)',
          data: regressaoConectada,
          borderColor: '#dc2626',
          backgroundColor: '#dc2626',
          borderDash: [19, 5],
          borderWidth: 2,
          pointRadius: 0,
          tension: 0.13
        }
      ]
    }
  })

  opcoes: ChartConfiguration<'line'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,

    plugins: {
      legend: {
        position: 'bottom',
        labels: {
          usePointStyle: true,
          padding: 20
        }
      }

    }
    ,
    scales: {
      x: {
        grid: {
          display: false
        },
        ticks: {
          color: '#b81b1b'
        }
      },


      y: {
        beginAtZero: true,
        grid: {
          color: '#a42222'
        },
        ticks: {
          color: '#666'
        }
      }
    }
  }

  produtoSelecionadoId = signal<number | undefined>(undefined);
  produtoSelecionadoNome = signal<string>('xx');

  selecionarProduto = output<number>();

  aoTrocarProduto(event: Event): void {
    const select = event.target as HTMLSelectElement;
    const idEscolhido = Number(select.value);

    if (Number.isNaN(idEscolhido) || select.value === '') {
      this.produtoSelecionadoId.set(undefined);
      this.produtoSelecionadoNome.set('xx');

      return;
    }

    this.produtoSelecionadoId.set(idEscolhido);

    const encontrado = (this.dadosSelecao() ?? []).find(
      item => item.idSelecao === idEscolhido
    );
    this.produtoSelecionadoNome.set(encontrado?.nomeSelecao ?? 'xx');
    this.selecionarProduto.emit(idEscolhido);
  }
}