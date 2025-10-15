import { Component, inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MenuItemInterface } from '../models';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { NgxStarsModule } from 'ngx-stars';
import { openDailog } from '../../../shared/utils/dailog-helper';
import { AddRating } from '../add-rating/add-rating';

@Component({
  selector: 'app-view-menu',
  imports: [CommonModule, MatButtonModule, MatDialogModule, NgxStarsModule],
  templateUrl: './view-menu.html',
  styleUrl: './view-menu.css'
})
export class ViewMenu {
  private dialogRef = inject(MatDialogRef<ViewMenu>);
  public data: MenuItemInterface = inject(MAT_DIALOG_DATA);
  private dailog = inject(MatDialog);

  cancel = (): void => this.dialogRef.close(null);

  openRatingDailog = (menuItemId: number) =>
      openDailog(this.dailog, AddRating, '500px', { menuItemId}).subscribe(result => result ? this.dialogRef.close(true) : null);
}
