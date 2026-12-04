import { Component } from '@angular/core';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration } from 'chart.js'
import { ImportarVendasService } from '../../services/importar-vendas/importar-vendas.service';

@Component({
  imports: [BaseChartDirective],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard {
  dados: ChartConfiguration<'line'>['data'] = {
    labels: ['Jan', 'Fev', 'Mar', 'Abr', 'Mai'],
    datasets: [
      {
        label: 'Vendas reais',
        data: [200, 250, 300],
        borderColor: '#474d59',
        backgroundColor: '#53565c',
        borderWidth: 3,
        pointRadius: 4,
        pointHoverRadius: 6,
        tension: 0.13
      },
      {
        label: 'Regressão linear',
        data: [null, 245, 300, 350, 340],
        borderColor: '#dc2626',
        backgroundColor: '#dc2626',
        borderDash: [19, 5],
        borderWidth: 2,
        pointRadius: 0,
        tension: 0.13
      }
    ]
  };
  opcoes: ChartConfiguration<'line'>['options'] = {
    responsive: true,
  maintainAspectRatio: false,   // deixa o gráfico usar a altura do container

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