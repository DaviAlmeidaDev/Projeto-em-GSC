import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RegistrarDinamicoButton } from './registrar-dinamico-button';

describe('RegistrarDinamicoButton', () => {
  let component: RegistrarDinamicoButton;
  let fixture: ComponentFixture<RegistrarDinamicoButton>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RegistrarDinamicoButton],
    }).compileComponents();

    fixture = TestBed.createComponent(RegistrarDinamicoButton);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
