import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RegistrarDinamicoForm } from './registrar-dinamico-form';

describe('RegistrarDinamicoForm', () => {
  let component: RegistrarDinamicoForm;
  let fixture: ComponentFixture<RegistrarDinamicoForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RegistrarDinamicoForm]
    })
      .compileComponents();

    fixture = TestBed.createComponent(RegistrarDinamicoForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
