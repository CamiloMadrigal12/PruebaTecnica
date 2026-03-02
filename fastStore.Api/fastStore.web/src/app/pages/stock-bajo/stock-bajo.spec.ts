import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StockBajo } from './stock-bajo';

describe('StockBajo', () => {
  let component: StockBajo;
  let fixture: ComponentFixture<StockBajo>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StockBajo],
    }).compileComponents();

    fixture = TestBed.createComponent(StockBajo);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
