import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddEditMenu } from './add-edit-menu';

describe('AddEditMenu', () => {
  let component: AddEditMenu;
  let fixture: ComponentFixture<AddEditMenu>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddEditMenu]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddEditMenu);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
