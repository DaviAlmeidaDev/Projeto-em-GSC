import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ImportarVendas } from './importar-vendas';

describe('ImportarVendas', () => {
  let component: ImportarVendas;
  let fixture: ComponentFixture<ImportarVendas>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ImportarVendas]
    })
      .compileComponents();

    fixture = TestBed.createComponent(ImportarVendas);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
