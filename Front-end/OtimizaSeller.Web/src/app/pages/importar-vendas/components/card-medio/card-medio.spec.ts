import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CardMedio } from './card-medio';

describe('CardMedio', () => {
  let component: CardMedio;
  let fixture: ComponentFixture<CardMedio>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CardMedio],
    }).compileComponents();

    fixture = TestBed.createComponent(CardMedio);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
