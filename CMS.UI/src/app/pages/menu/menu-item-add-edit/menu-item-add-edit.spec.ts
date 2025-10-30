import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MenuItemAddEdit } from './menu-item-add-edit';

describe('MenuItemAddEdit', () => {
  let component: MenuItemAddEdit;
  let fixture: ComponentFixture<MenuItemAddEdit>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MenuItemAddEdit]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MenuItemAddEdit);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
