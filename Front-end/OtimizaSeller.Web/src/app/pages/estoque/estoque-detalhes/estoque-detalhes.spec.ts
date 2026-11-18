import { ComponentFixture, TestBed } from '@angular/core/testing';
import { EstoqueDetalhes } from './estoque-detalhes';

describe('EstoqueDetalhes', () => {
  let component: EstoqueDetalhes;
  let fixture: ComponentFixture<EstoqueDetalhes>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EstoqueDetalhes],
    }).compileComponents();

    fixture = TestBed.createComponent(EstoqueDetalhes);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
