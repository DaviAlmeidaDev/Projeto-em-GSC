import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ClienteNovo } from './cliente-novo';

describe('ClienteNovo', () => {
  let component: ClienteNovo;
  let fixture: ComponentFixture<ClienteNovo>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ClienteNovo],
    }).compileComponents();

    fixture = TestBed.createComponent(ClienteNovo);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
