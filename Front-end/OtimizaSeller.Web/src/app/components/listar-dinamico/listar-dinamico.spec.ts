import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ListarDinamico } from './listar-dinamico';

describe('ListarDinamico', () => {
  let component: ListarDinamico;
  let fixture: ComponentFixture<ListarDinamico>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ListarDinamico],
    }).compileComponents();

    fixture = TestBed.createComponent(ListarDinamico);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
