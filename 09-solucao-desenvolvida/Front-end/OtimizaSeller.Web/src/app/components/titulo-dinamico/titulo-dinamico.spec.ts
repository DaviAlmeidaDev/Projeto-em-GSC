import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TituloDinamico } from './titulo-dinamico';

describe('TituloDinamico', () => {
  let component: TituloDinamico;
  let fixture: ComponentFixture<TituloDinamico>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TituloDinamico],
    }).compileComponents();

    fixture = TestBed.createComponent(TituloDinamico);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
