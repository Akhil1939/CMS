import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AvailableSlot } from './available-slot';

describe('AvailableSlot', () => {
  let component: AvailableSlot;
  let fixture: ComponentFixture<AvailableSlot>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AvailableSlot]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AvailableSlot);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
