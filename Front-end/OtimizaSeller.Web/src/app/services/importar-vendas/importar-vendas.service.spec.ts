import { TestBed } from '@angular/core/testing';
import { ImportarVendasService } from './importar-vendas.service';

describe('ImportarVendasService', () => {
  let service: ImportarVendasService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ImportarVendasService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
