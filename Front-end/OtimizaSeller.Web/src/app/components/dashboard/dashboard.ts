import { Component } from '@angular/core';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration } from 'chart.js';

@Component({
  imports: [BaseChartDirective],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard {
  // Dados do gráfico (exemplo de vendas por mês)
  dados: ChartConfiguration<'line'>['data'] = {
    labels: ['Jan', 'Fev', 'Mar', 'Abr', 'Mai'],
    datasets: [
      {
        label: 'Vendas reais',
        data: [ 200, 250, 300],
        borderColor: '#2563eb',
        backgroundColor: '#2563eb',
        borderWidth: 3,
        pointRadius: 4,
        pointHoverRadius: 6,
        tension: 0.13
      },
      {
        label: 'Regressão linear',
        data: [91, 31,21,131, 171, 211, 251, 291],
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