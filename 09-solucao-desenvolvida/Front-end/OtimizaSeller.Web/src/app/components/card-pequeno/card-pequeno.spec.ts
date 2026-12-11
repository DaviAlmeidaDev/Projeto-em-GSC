import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CardPequeno } from './card-pequeno';

describe('CardPequeno', () => {
  let component: CardPequeno;
  let fixture: ComponentFixture<CardPequeno>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CardPequeno],
    }).compileComponents();

    fixture = TestBed.createComponent(CardPequeno);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
