import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserMenuLayout } from './user-menu-layout';

describe('UserMenuLayout', () => {
  let component: UserMenuLayout;
  let fixture: ComponentFixture<UserMenuLayout>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserMenuLayout]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserMenuLayout);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
