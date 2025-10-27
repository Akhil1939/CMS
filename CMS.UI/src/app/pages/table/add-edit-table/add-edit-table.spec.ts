import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddEditTable } from './add-edit-table';

describe('AddEditTable', () => {
  let component: AddEditTable;
  let fixture: ComponentFixture<AddEditTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddEditTable]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddEditTable);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
