import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ButtonMenssagem } from './button-menssagem';

describe('ButtonMenssagem', () => {
  let component: ButtonMenssagem;
  let fixture: ComponentFixture<ButtonMenssagem>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ButtonMenssagem],
    }).compileComponents();

    fixture = TestBed.createComponent(ButtonMenssagem);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
