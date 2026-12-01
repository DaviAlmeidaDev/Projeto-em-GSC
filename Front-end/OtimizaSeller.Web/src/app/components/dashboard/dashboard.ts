import { Component } from '@angular/core';
<<<<<<< HEAD
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration } from 'chart.js';
import { ImportarVendasService } from '../../services/importar-vendas/importar-vendas.service';
=======
>>>>>>> parent of 365194f (add: estrura inicial do grafico de previsao)

@Component({
  imports: [],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
<<<<<<< HEAD
export class Dashboard {

  constructor(private service: ImportarVendasService) { }

  carregarPrevisao(idProduto: number): void {
    if (!idProduto || idProduto <= 0) return;

    this.service.gerarPrevisaoProduto(idProduto).subscribe({
      next: (res) => {
        const normais = res.dados?.dadosNormais ?? [];
        const previsao = res.dados?.regressaoLinear ?? [];

        const labels = [...normais, ...previsao].map(d => this.formatarData(d.dataVenda));

        // Vendas reais: valores históricos, depois null nos dias previstos
        const vendasReais: (number | null)[] = [
          ...normais.map(d => d.numeroVenda),
          ...previsao.map(() => null)
        ];

        // Regressão: null no histórico (exceto o último ponto, para a linha conectar) + previsão
        const regressao: (number | null)[] = [
          ...normais.map((d, i) => (i === normais.length - 1 ? d.numeroVenda : null)),
          ...previsao.map(d => d.numeroVenda)
        ];

        // Novo objeto para o ng2-charts redesenhar o gráfico
        this.dados = {
          labels,
          datasets: [
            { ...this.dados.datasets[0], data: vendasReais },
            { ...this.dados.datasets[1], data: regressao }
          ]
        };
      },
      error: (err) => console.error('Erro ao gerar previsão', err)
    });
  }

  // "2026-11-05" -> "05/11" (sem new Date, evita bug de fuso horário)
  private formatarData(data: string): string {
    const [, mes, dia] = data.split('-');
    return `${dia}/${mes}`;
  }

  dados: ChartConfiguration<'line'>['data'] = {
    labels: [],
    datasets: [
      {
        label: 'Vendas reais',
        data: [],
        borderColor: '#2563eb',
        backgroundColor: '#2563eb',
        borderWidth: 3,
        pointRadius: 4,
        pointHoverRadius: 6,
        tension: 0.13
      },
      {
        label: 'Regressão linear',
        data: [],
        borderColor: '#dc2626',
        backgroundColor: '#dc2626',
        borderDash: [19, 5],
        borderWidth: 2,
        pointRadius: 0,
        tension: 0.3
      }
    ]
  };

  opcoes: ChartConfiguration<'line'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,

    plugins: {
      legend: {
        position: 'top',
        labels: {
          usePointStyle: true,
          padding: 20
        }
      },

      title: {
        display: true,
        text: 'Vendas e previsão',
        align: 'start',
        font: {
          size: 18,
          weight: 'bold'
        },
        padding: {
          bottom: 20
        }
      }
    },

    scales: {
      x: {
        grid: {
          display: false
        },
        ticks: {
          color: '#666'
        }
      },

      y: {
        beginAtZero: true,
        grid: {
          color: '#eeeeee'
        },
        ticks: {
          color: '#666'
        }
      }
    }
  }
}
=======
export class Dashboard {}
>>>>>>> parent of 365194f (add: estrura inicial do grafico de previsao)
